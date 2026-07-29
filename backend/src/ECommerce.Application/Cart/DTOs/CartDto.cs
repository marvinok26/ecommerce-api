namespace ECommerce.Application.Cart.DTOs;

public record CartItemDto(
    Guid Id,
    Guid ProductId,
    string ProductName,
    string? ProductImageUrl,
    decimal UnitPrice,
    int Quantity,
    decimal LineTotal,
    int AvailableStock);

public record CartDto(Guid Id, IReadOnlyList<CartItemDto> Items, decimal Subtotal);
