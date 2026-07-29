namespace ECommerce.Application.Products.DTOs;

public record ProductDto(
    Guid Id,
    string Sku,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    string? ImageUrl,
    bool IsActive,
    Guid CategoryId,
    string CategoryName);
