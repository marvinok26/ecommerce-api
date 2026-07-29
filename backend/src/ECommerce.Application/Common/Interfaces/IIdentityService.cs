namespace ECommerce.Application.Common.Interfaces;

public record CreateUserResult(bool Succeeded, Guid? UserId, IReadOnlyList<string> Errors);

public record UserAccount(Guid Id, string Email, string FullName, IReadOnlyList<string> Roles, bool LockedOut);

/// <summary>No MFA here by design: this is a customer-facing storefront (public self-registration,
/// low-friction checkout), not an internal system handling payroll/patient data — see the Hospital
/// and Employee Management projects for where TOTP MFA is actually warranted.</summary>
public interface IIdentityService
{
    Task<CreateUserResult> CreateUserAsync(string email, string fullName, string password, string role, CancellationToken ct = default);
    Task<UserAccount?> FindByEmailAsync(string email, CancellationToken ct = default);
    Task<UserAccount?> FindByIdAsync(Guid id, CancellationToken ct = default);

    /// <summary>Validates credentials and records failed attempts, tripping ASP.NET Core Identity lockout after repeated failures.</summary>
    Task<bool> CheckPasswordAsync(Guid userId, string password, CancellationToken ct = default);
    Task<bool> IsLockedOutAsync(Guid userId, CancellationToken ct = default);

    Task<(IReadOnlyList<UserAccount> Users, int TotalCount)> ListUsersAsync(
        int page, int pageSize, string? search, string? role, CancellationToken ct = default);

    Task SetLockoutAsync(Guid userId, bool locked, CancellationToken ct = default);
    Task<int> CountUsersInRoleAsync(string role, CancellationToken ct = default);
    Task<int> CountAllUsersAsync(CancellationToken ct = default);
}
