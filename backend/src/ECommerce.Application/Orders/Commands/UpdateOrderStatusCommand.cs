using FluentValidation;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Orders.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Orders.Commands;

/// <summary>Admin-only fulfillment step: Paid orders move to Shipped, then Delivered. Payment
/// status itself is never set here — that only ever changes through the payment webhook.</summary>
public record UpdateOrderStatusCommand(Guid OrderId, OrderStatus Status) : IRequest<OrderDto>;

public class UpdateOrderStatusCommandValidator : AbstractValidator<UpdateOrderStatusCommand>
{
    public UpdateOrderStatusCommandValidator()
    {
        RuleFor(x => x.Status).Must(s => s is OrderStatus.Shipped or OrderStatus.Delivered or OrderStatus.Cancelled)
            .WithMessage("Status can only be set to Shipped, Delivered, or Cancelled here.");
    }
}

public class UpdateOrderStatusCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    : IRequestHandler<UpdateOrderStatusCommand, OrderDto>
{
    public async Task<OrderDto> Handle(UpdateOrderStatusCommand request, CancellationToken ct)
    {
        var order = await unitOfWork.Orders.GetByIdAsync(request.OrderId, ct)
            ?? throw new NotFoundException(nameof(Order), request.OrderId);

        if (request.Status == OrderStatus.Shipped && order.Status != OrderStatus.Paid)
            throw new DomainException("Only a paid order can be marked as shipped.");
        if (request.Status == OrderStatus.Delivered && order.Status != OrderStatus.Shipped)
            throw new DomainException("Only a shipped order can be marked as delivered.");

        order.Status = request.Status;
        unitOfWork.Orders.Update(order);
        await unitOfWork.SaveChangesAsync(ct);

        await auditService.LogAsync(AuditAction.Update, nameof(Order), order.Id.ToString(),
            newValues: new { order.Status }, ct: ct);

        // Reload with items for a complete DTO (GetByIdAsync above doesn't eager-load them).
        var withItems = await unitOfWork.Orders.Query().Include(o => o.Items).FirstAsync(o => o.Id == order.Id, ct);
        return CreateOrderCommandHandler.ToDto(withItems);
    }
}
