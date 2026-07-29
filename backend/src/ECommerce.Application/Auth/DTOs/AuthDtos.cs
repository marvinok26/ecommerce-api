namespace ECommerce.Application.Auth.DTOs;

public record UserProfileDto(Guid Id, string Email, string FullName, IReadOnlyList<string> Roles);

public record LoginResultDto(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc, UserProfileDto User);

public record RefreshResultDto(string AccessToken, DateTimeOffset AccessTokenExpiresAtUtc);
