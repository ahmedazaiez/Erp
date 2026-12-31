using Erp.Users.Application.Dtos;
using Erp.Users.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Erp.Users.Api.Controllers;

/// <summary>Login for the SPA: credentials are posted here, never to a Keycloak page.</summary>
[ApiController]
[Route("api/auth")]
[AllowAnonymous]
public sealed class AuthController(IAuthService auth) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginInput input, CancellationToken ct)
    {
        var (tokens, error) = await auth.LoginAsync(input, ct);
        return tokens is null ? Unauthorized(new { error }) : Ok(tokens);
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshInput input, CancellationToken ct)
    {
        var (tokens, error) = await auth.RefreshAsync(input, ct);
        return tokens is null ? Unauthorized(new { error }) : Ok(tokens);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout(RefreshInput input, CancellationToken ct)
    {
        await auth.LogoutAsync(input, ct);
        return NoContent();
    }
}