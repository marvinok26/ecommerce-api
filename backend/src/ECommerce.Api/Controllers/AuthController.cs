using System.Security.Claims;
using Asp.Versioning;
using ECommerce.Application.Auth.Commands;
using ECommerce.Application.Auth.DTOs;
using ECommerce.Application.Common.Interfaces;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[EnableRateLimiting("auth")]
public class AuthController(ISender mediator, IIdentityService identityService) : ControllerBase
{
    private const string RefreshCookieName = "refreshToken";

    /// <summary>POST /api/v1/auth/register — 201 with the created profile. Customers self-register; the Admin account is seeded.</summary>
    [HttpPost("register")]
    [AllowAnonymous]
    public async Task<ActionResult<UserProfileDto>> Register(RegisterRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new RegisterCommand(request.Email, request.FullName, request.Password), ct);
        return CreatedAtAction(nameof(Register), new { }, result);
    }

    /// <summary>POST /api/v1/auth/login — 200 with an access token; sets the refresh token as an httpOnly cookie.</summary>
    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResultDto>> Login(LoginRequest request, CancellationToken ct)
    {
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var result = await mediator.Send(new LoginCommand(request.Email, request.Password, ip, Request.Headers.UserAgent.ToString()), ct);

        SetRefreshCookie(result.RawRefreshToken, result.RefreshTokenExpiresAtUtc);
        return Ok(result.Response);
    }

    /// <summary>
    /// POST /api/v1/auth/refresh — the frontend calls this whenever an access token expires or a
    /// request 401s. Reads the refresh token only from the httpOnly cookie (never from the body),
    /// which is also what makes this endpoint immune to CSRF: a forged cross-site request can carry
    /// the cookie automatically, but SameSite=Strict on the cookie stops it from being sent on
    /// cross-origin requests in the first place, and the response is useless to an attacker anyway
    /// since it can't be read cross-origin (CORS blocks the response body).
    /// </summary>
    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<RefreshResultDto>> Refresh(CancellationToken ct)
    {
        var rawToken = Request.Cookies[RefreshCookieName];
        if (string.IsNullOrEmpty(rawToken))
            return Unauthorized(new { message = "No active session." });

        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var (response, newRawToken, newExpiry) = await mediator.Send(new RefreshTokenCommand(rawToken, ip), ct);

        SetRefreshCookie(newRawToken, newExpiry);
        return Ok(response);
    }

    /// <summary>POST /api/v1/auth/logout — 204, revokes the refresh token and clears the cookie.</summary>
    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        var rawToken = Request.Cookies[RefreshCookieName];
        var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (!string.IsNullOrEmpty(rawToken))
            await mediator.Send(new LogoutCommand(rawToken, ip, Guid.TryParse(userId, out var id) ? id : null), ct);

        Response.Cookies.Delete(RefreshCookieName);
        return NoContent();
    }

    /// <summary>GET /api/v1/auth/me — used by the frontend right after a silent token refresh to rehydrate the profile.</summary>
    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<UserProfileDto>> Me(CancellationToken ct)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var user = await identityService.FindByIdAsync(userId, ct);
        if (user is null) return NotFound();

        return Ok(new UserProfileDto(user.Id, user.Email, user.FullName, user.Roles));
    }

    private void SetRefreshCookie(string rawToken, DateTimeOffset expiresAtUtc)
    {
        Response.Cookies.Append(RefreshCookieName, rawToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = true,
            SameSite = SameSiteMode.Strict,
            Expires = expiresAtUtc,
            Path = "/api/v1/auth"
        });
    }
}

public record RegisterRequest(string Email, string FullName, string Password);
public record LoginRequest(string Email, string Password);
