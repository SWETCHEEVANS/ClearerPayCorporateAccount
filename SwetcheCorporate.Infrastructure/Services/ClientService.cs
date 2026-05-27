using System.Security.Cryptography;
using Microsoft.EntityFrameworkCore;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;
using SwetcheCorporate.Domain.Entities;
using SwetcheCorporate.Infrastructure.Data; // Replace with your actual DbContext namespace

namespace SwetcheCorporate.Infrastructure.Services;

public class ClientService : IClientService
{
    private readonly SwetchDbContext _context;

    public ClientService(SwetchDbContext context)
    {
        _context = context;
    }

    public async Task<ClientRegistrationResponse> RegisterClientAsync(
        string appName,
        string description
    )
    {
        string appId = "SW-" + Guid.NewGuid().ToString("N").Substring(0, 8).ToUpper();
        string rawAppKey = GenerateSecureSecret();

        var client = new Client
        {
            AppName = appName,
            AppId = appId,
            AppKeyHash = BCrypt.Net.BCrypt.HashPassword(rawAppKey),
            Description = description,
            Status = "Active",
            CreatedAt = DateTime.UtcNow,
        };

        _context.Clients.Add(client);
        await _context.SaveChangesAsync();

        return new ClientRegistrationResponse { AppId = appId, AppKey = rawAppKey };
    }

    public async Task<Client?> ValidateClientAsync(string appId, string appKey)
    {
        var client = await _context.Clients.FirstOrDefaultAsync(c =>
            c.AppId == appId && c.Status == "Active"
        );

        if (client == null)
            return null;

        bool isValid = BCrypt.Net.BCrypt.Verify(appKey, client.AppKeyHash);
        if (isValid)
        {
            client.LastUsedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return client;
        }
        return null;
    }

    public async Task<bool> UpdateClientStatusAsync(string appId, string status)
    {
        var client = await _context.Clients.FirstOrDefaultAsync(c => c.AppId == appId);
        if (client == null)
            return false;

        client.Status = status; // e.g., "Disabled" or "Active"
        await _context.SaveChangesAsync();
        return true;
    }

    private string GenerateSecureSecret()
    {
        var buffer = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(buffer);
        return Convert.ToBase64String(buffer).Replace("+", "").Replace("/", "").Substring(0, 40);
    }
}
