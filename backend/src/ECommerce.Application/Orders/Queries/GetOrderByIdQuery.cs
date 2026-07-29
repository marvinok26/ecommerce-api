using ECommerce.Application.Orders.Commands;
using ECommerce.Application.Orders.DTOs;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Orders.Queries;

/// <summary>CustomerUserId is null for Admin (can view any order); set to enforce that a
/// Customer can only view their own order.</summary>
public record GetOrderByIdQuery(Guid Id, Guid? CustomerUserId) : IRequest<OrderDto>;

public class GetOrderByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetOrderByIdQuery, OrderDto>
{
    public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken ct)
    {
        var query = unitOfWork.Orders.Query().Include(o => o.Items).Where(o => o.Id == request.Id);

        if (request.CustomerUserId is not null)
            query = query.Where(o => o.CustomerUserId == request.CustomerUserId);

        var order = await query.FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Order), request.Id);

        return CreateOrderCommandHandler.ToDto(order);
    }
}
