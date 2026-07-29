namespace ECommerce.Domain.Enums;

/// <summary>Well-known role names used across RBAC checks. Mirrors seeded ASP.NET Core Identity roles.</summary>
public static class Roles
{
    public const string Admin = "Admin";
    public const string Customer = "Customer";

    public static readonly IReadOnlyList<string> All = [Admin, Customer];
}
