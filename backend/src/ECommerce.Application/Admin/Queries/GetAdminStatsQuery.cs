using ECommerce.Application.Admin.DTOs;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Admin.Queries;

/// <summary>
/// One call backs the entire admin overview. Every step here is sequential, not Task.WhenAll —
/// they all share one scoped DbContext (via IUnitOfWork/UserManager), and EF Core throws on
/// concurrent operations against the same instance.
/// </summary>
public record GetAdminStatsQuery : IRequest<AdminStatsDto>;

public class GetAdminStatsQueryHandler(IUnitOfWork unitOfWork, IIdentityService identityService)
    : IRequestHandler<GetAdminStatsQuery, AdminStatsDto>
{
    public async Task<AdminStatsDto> Handle(GetAdminStatsQuery request, CancellationToken ct)
    {
        var totalProducts = await unitOfWork.Products.Query().CountAsync(ct);
        var totalCategories = await unitOfWork.Categories.Query().CountAsync(ct);
        var totalUsers = await identityService.CountAllUsersAsync(ct);

        var ordersByStatus = await unitOfWork.Orders.Query()
            .GroupBy(o => o.Status)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .ToListAsync(ct);

        var pendingOrders = await unitOfWork.Orders.Query().CountAsync(o => o.Status == OrderStatus.Pending, ct);

        var revenue = await unitOfWork.Orders.Query()
            .Where(o => o.Status == OrderStatus.Paid || o.Status == OrderStatus.Shipped || o.Status == OrderStatus.Delivered)
            .SumAsync(o => (decimal?)o.Total, ct) ?? 0m;

        var usersByRole = new Dictionary<string, int>();
        foreach (var role in Roles.All)
            usersByRole[role] = await identityService.CountUsersInRoleAsync(role, ct);

        return new AdminStatsDto(
            totalUsers,
            totalProducts,
            totalCategories,
            usersByRole,
            ordersByStatus.ToDictionary(x => x.Status.ToString(), x => x.Count),
            revenue,
            pendingOrders);
    }
}
