using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SwetcheCorporate.Application.Constants;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Infrastructure.Configuration;
using SwetcheCorporate.Infrastructure.Data;

namespace SwetcheCorporate.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly ISwetchDbContext _context;
    private readonly IClientService _clientService;
    private readonly JwtSettings _jwtSettings;

    public AuthService(
        ISwetchDbContext context,
        IClientService clientService,
        JwtSettings jwtSettings
    )
    {
        _context = context;
        _clientService = clientService;
        _jwtSettings = jwtSettings;
    }

    public async Task<TokenResponse?> AuthenticateAsync(TokenRequest request)
    {
        var client = await _clientService.ValidateClientAsync(request.AppId, request.AppKey);
        if (client == null)
            return null;

        var accessToken = GenerateJwtToken(client.AppId, client.AppName);
        var refreshToken = GenerateSecureRandomString();

        // Update Client with Refresh Token info
        client.RefreshToken = refreshToken;
        client.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _context.SaveChangesAsync();

        return new TokenResponse
        {
            Token = accessToken,
            RefreshToken = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddHours(2),
        };
    }

    public async Task<TokenResponse?> RefreshTokenAsync(RefreshRequest request)
    {
        var client = await _context.Clients.FirstOrDefaultAsync(c =>
            c.RefreshToken == request.RefreshToken
        );

        if (client == null || client.RefreshTokenExpiry < DateTime.UtcNow)
            return null;

        var newAccessToken = GenerateJwtToken(client.AppId, client.AppName);
        var newRefreshToken = GenerateSecureRandomString();

        client.RefreshToken = newRefreshToken;
        client.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
        await _context.SaveChangesAsync();

        return new TokenResponse { Token = newAccessToken, RefreshToken = newRefreshToken };
    }

    private string GenerateJwtToken(string appId, string appName)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        //var key = Encoding.ASCII.GetBytes(_jwtSettings.Secret);
        var key = Encoding.UTF8.GetBytes(_jwtSettings.Secret);
        // For now, we grant all scopes to a valid client.
        // Later, we can pull these from the Database per Client.
        var scopes = new[]
        {
            AuthScopes.ReadBalance,
            AuthScopes.InitiatePayout,
            AuthScopes.ViewTransactions,
        };

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, appId),
            new Claim("AppName", appName),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()), // Unique Token ID
        };

        // Add each scope as an individual claim
        foreach (var scope in scopes)
        {
            claims.Add(new Claim("scope", scope));
        }

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddHours(2),
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = new SigningCredentials(
                new SymmetricSecurityKey(key),
                SecurityAlgorithms.HmacSha256Signature
            ),
        };

        return tokenHandler.WriteToken(tokenHandler.CreateToken(tokenDescriptor));
    }

    public string GenerateUserToken(
        string userId,
        string email,
        string firstName,
        string lastName,
        string phoneNumber,
        string swetcheId,
        string clientId,
        string role
    )
    {
        var claims = new List<Claim>
        {
            // Standard Claims
            new Claim(ClaimTypes.NameIdentifier, userId),
            new Claim(ClaimTypes.Email, email),
            // Custom Swetche Identity Claims
            new Claim("firstname", firstName),
            new Claim("lastname", lastName),
            new Claim("phone", phoneNumber),
            new Claim("swetcheId", swetcheId),
            // Contextual Claims
            new Claim("ClientId", clientId),
            new Claim("IdentityType", "User"),
            new Claim("Role", role),
            new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        };

        // User-specific scopes
        var userScopes = new[] { AuthScopes.ViewTransactions, "user.profile" };
        foreach (var scope in userScopes)
        {
            claims.Add(new Claim("scope", scope));
        }

        // Set a tighter expiry for human users (60 minutes)
        return BuildToken(claims, DateTime.UtcNow.AddMinutes(60));
    }

    private string BuildToken(IEnumerable<Claim> claims, DateTime expiry)
    {
        // 1. Prepare the Key
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

        // 2. Define the Token Blueprint
        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = expiry,
            Issuer = _jwtSettings.Issuer,
            Audience = _jwtSettings.Audience,
            SigningCredentials = creds,
        };

        // 3. Generate and Write the Token
        var tokenHandler = new JwtSecurityTokenHandler();
        var token = tokenHandler.CreateToken(tokenDescriptor);

        return tokenHandler.WriteToken(token);
    }

    private string GenerateSecureRandomString()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }
}
