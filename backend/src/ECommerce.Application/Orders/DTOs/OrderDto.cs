using ECommerce.Domain.Enums;

namespace ECommerce.Application.Orders.DTOs;

public record OrderItemDto(Guid Id, Guid ProductId, string ProductName, decimal UnitPrice, int Quantity, decimal LineTotal);

public record OrderDto(
    Guid Id,
    string OrderNumber,
    OrderStatus Status,
    string ShippingFullName,
    string ShippingPhone,
    string ShippingAddressLine1,
    string? ShippingAddressLine2,
    string ShippingCity,
    decimal Total,
    IReadOnlyList<OrderItemDto> Items,
    DateTimeOffset CreatedAtUtc);
