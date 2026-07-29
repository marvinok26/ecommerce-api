using ECommerce.Application.Common.Extensions;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Orders.Commands;
using ECommerce.Application.Orders.DTOs;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Orders.Queries;

/// <summary>CustomerUserId is null for Admin (sees every order); set for a Customer's own
/// order history — resolved server-side in the controller, never trusted from a query param.</summary>
public record GetOrdersQuery(PaginationQuery Pagination, Guid? CustomerUserId, OrderStatus? Status) : IRequest<PagedResult<OrderDto>>;

public class GetOrdersQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetOrdersQuery, PagedResult<OrderDto>>
{
    private static readonly IReadOnlyDictionary<string, string> SortableFields = new Dictionary<string, string>
    {
        ["createdat"] = nameof(Domain.Entities.Order.CreatedAtUtc),
        ["total"] = nameof(Domain.Entities.Order.Total),
    };

    public async Task<PagedResult<OrderDto>> Handle(GetOrdersQuery request, CancellationToken ct)
    {
        var query = unitOfWork.Orders.Query().Include(o => o.Items).AsQueryable();

        if (request.CustomerUserId is not null) query = query.Where(o => o.CustomerUserId == request.CustomerUserId);
        if (request.Status is not null) query = query.Where(o => o.Status == request.Status);

        return await query.ToPagedResultAsync(
            request.Pagination,
            CreateOrderCommandHandler.ToDto,
            SortableFields,
            defaultSortField: nameof(Domain.Entities.Order.CreatedAtUtc),
            ct);
    }
}
