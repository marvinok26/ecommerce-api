using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Infrastructure.Services;

public class TokenService(IOptions<JwtSettings> jwtOptions, IRefreshTokenRepository refreshTokens) : ITokenService
{
    private readonly JwtSettings _settings = jwtOptions.Value;

    public AccessTokenResult GenerateAccessToken(Guid userId, string email, IReadOnlyList<string> roles)
    {
        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, userId.ToString()),
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Email, email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var expires = DateTimeOffset.UtcNow.AddMinutes(_settings.AccessTokenMinutes);
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.Secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: expires.UtcDateTime,
            signingCredentials: creds);

        return new AccessTokenResult(new JwtSecurityTokenHandler().WriteToken(token), expires);
    }

    public async Task<RefreshTokenResult> IssueRefreshTokenAsync(Guid userId, string ipAddress, CancellationToken ct = default)
    {
        var raw = GenerateSecureRandomToken();
        var absoluteExpiry = DateTimeOffset.UtcNow.AddDays(_settings.RefreshTokenAbsoluteDays);

        var entity = new RefreshToken
        {
            UserId = userId,
            TokenHash = Hash(raw),
            AbsoluteExpiresAtUtc = absoluteExpiry,
            LastUsedAtUtc = DateTimeOffset.UtcNow,
            CreatedByIp = ipAddress
        };

        await refreshTokens.AddAsync(entity, ct);
        await refreshTokens.SaveChangesAsync(ct);

        return new RefreshTokenResult(raw, absoluteExpiry);
    }

    public async Task<(Guid userId, RefreshTokenResult newToken)?> ValidateAndRotateAsync(string rawToken, string ipAddress, CancellationToken ct = default)
    {
        var existing = await refreshTokens.GetByTokenHashAsync(Hash(rawToken), ct);
        if (existing is null || !existing.IsActive)
            return null;

        var idleDeadline = existing.LastUsedAtUtc.AddMinutes(_settings.RefreshTokenIdleMinutes);
        if (idleDeadline < DateTimeOffset.UtcNow)
        {
            existing.RevokedAtUtc = DateTimeOffset.UtcNow;
            existing.RevokedByIp = ipAddress;
            await refreshTokens.SaveChangesAsync(ct);
            return null;
        }

        var newRaw = GenerateSecureRandomToken();
        var newHash = Hash(newRaw);

        existing.RevokedAtUtc = DateTimeOffset.UtcNow;
        existing.RevokedByIp = ipAddress;
        existing.ReplacedByTokenHash = newHash;

        var replacement = new RefreshToken
        {
            UserId = existing.UserId,
            TokenHash = newHash,
            AbsoluteExpiresAtUtc = existing.AbsoluteExpiresAtUtc,
            LastUsedAtUtc = DateTimeOffset.UtcNow,
            CreatedByIp = ipAddress
        };

        await refreshTokens.AddAsync(replacement, ct);
        await refreshTokens.SaveChangesAsync(ct);

        return (existing.UserId, new RefreshTokenResult(newRaw, replacement.AbsoluteExpiresAtUtc));
    }

    public async Task RevokeAsync(string rawToken, string ipAddress, CancellationToken ct = default)
    {
        var existing = await refreshTokens.GetByTokenHashAsync(Hash(rawToken), ct);
        if (existing is null || !existing.IsActive) return;

        existing.RevokedAtUtc = DateTimeOffset.UtcNow;
        existing.RevokedByIp = ipAddress;
        await refreshTokens.SaveChangesAsync(ct);
    }

    private static string GenerateSecureRandomToken() => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

    private static string Hash(string raw) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(raw)));
}
