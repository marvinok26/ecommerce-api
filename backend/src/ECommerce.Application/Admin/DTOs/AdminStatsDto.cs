namespace ECommerce.Application.Admin.DTOs;

public record AdminStatsDto(
    int TotalUsers,
    int TotalProducts,
    int TotalCategories,
    IReadOnlyDictionary<string, int> UsersByRole,
    IReadOnlyDictionary<string, int> OrdersByStatus,
    decimal RevenueFromPaidOrders,
    int PendingOrders);
