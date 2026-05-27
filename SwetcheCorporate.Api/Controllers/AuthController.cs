using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Mvc;
using SwetcheCorporate.Application.DTOs;
using SwetcheCorporate.Application.Interfaces;

namespace SwetcheCorporate.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IClientService _clientService;

    public AuthController(IAuthService authService, IClientService clientService)
    {
        _authService = authService;
        _clientService = clientService;
    }

    [HttpPost("token")]
    public async Task<IActionResult> GenerateToken([FromBody] TokenRequest request)
    {
        var result = await _authService.AuthenticateAsync(request);
        return result != null ? Ok(result) : Unauthorized(new { message = "Invalid credentials" });
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh([FromBody] RefreshRequest request)
    {
        var result = await _authService.RefreshTokenAsync(request);
        return result != null ? Ok(result) : Unauthorized(new { message = "Invalid or expired token" });
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] ClientRegistrationRequest request)
    {
        var result = await _clientService.RegisterClientAsync(request.AppName, request.Description);
        return Ok(result);
    }
}
