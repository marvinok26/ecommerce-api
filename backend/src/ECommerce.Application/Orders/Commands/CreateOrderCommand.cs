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

/// <summary>
/// Checkout: snapshots the customer's cart into an Order + OrderItems (so later price/name
/// changes never rewrite history), decrements stock, clears the cart, and opens a Pending
/// Payment with a fresh idempotency key ready for the (simulated) gateway to settle.
/// </summary>
public record CreateOrderCommand(
    Guid CustomerUserId,
    string ShippingFullName,
    string ShippingPhone,
    string ShippingAddressLine1,
    string? ShippingAddressLine2,
    string ShippingCity) : IRequest<OrderDto>;

public class CreateOrderCommandValidator : AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(x => x.ShippingFullName).NotEmpty().MaximumLength(150);
        RuleFor(x => x.ShippingPhone).NotEmpty().Matches(@"^\+[1-9]\d{7,14}$").WithMessage("Phone number must be in international E.164 format.");
        RuleFor(x => x.ShippingAddressLine1).NotEmpty().MaximumLength(200);
        RuleFor(x => x.ShippingCity).NotEmpty().MaximumLength(100);
    }
}

public class CreateOrderCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    : IRequestHandler<CreateOrderCommand, OrderDto>
{
    public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken ct)
    {
        var cart = await unitOfWork.Carts.Query()
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.CustomerUserId == request.CustomerUserId, ct);

        if (cart is null || cart.Items.Count == 0)
            throw new DomainException("Your cart is empty.");

        foreach (var item in cart.Items)
        {
            if (item.Quantity > item.Product!.StockQuantity)
                throw new DomainException($"Only {item.Product.StockQuantity} unit(s) of '{item.Product.Name}' are in stock.");
        }

        var order = new Order
        {
            OrderNumber = $"ORD-{DateTimeOffset.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}",
            CustomerUserId = request.CustomerUserId,
            Status = OrderStatus.Pending,
            ShippingFullName = request.ShippingFullName,
            ShippingPhone = request.ShippingPhone,
            ShippingAddressLine1 = request.ShippingAddressLine1,
            ShippingAddressLine2 = request.ShippingAddressLine2,
            ShippingCity = request.ShippingCity,
        };

        foreach (var item in cart.Items)
        {
            var lineTotal = item.Product!.Price * item.Quantity;
            order.Items.Add(new OrderItem
            {
                ProductId = item.ProductId,
                ProductNameSnapshot = item.Product.Name,
                UnitPriceSnapshot = item.Product.Price,
                Quantity = item.Quantity,
                LineTotal = lineTotal
            });

            item.Product.StockQuantity -= item.Quantity;
            unitOfWork.Products.Update(item.Product);
        }

        order.Total = order.Items.Sum(i => i.LineTotal);

        order.Payments.Add(new Payment
        {
            Amount = order.Total,
            Status = PaymentStatus.Pending,
            IdempotencyKey = Guid.NewGuid().ToString("N")
        });

        await unitOfWork.Orders.AddAsync(order, ct);

        foreach (var item in cart.Items)
            unitOfWork.CartItems.Remove(item);

        await unitOfWork.SaveChangesAsync(ct);

        await auditService.LogAsync(AuditAction.Create, nameof(Order), order.Id.ToString(),
            newValues: new { order.OrderNumber, order.Total, ItemCount = order.Items.Count }, ct: ct);

        return ToDto(order);
    }

    internal static OrderDto ToDto(Order order) => new(
        order.Id, order.OrderNumber, order.Status, order.ShippingFullName, order.ShippingPhone,
        order.ShippingAddressLine1, order.ShippingAddressLine2, order.ShippingCity, order.Total,
        order.Items.Select(i => new OrderItemDto(i.Id, i.ProductId, i.ProductNameSnapshot, i.UnitPriceSnapshot, i.Quantity, i.LineTotal)).ToList(),
        order.CreatedAtUtc);
}
