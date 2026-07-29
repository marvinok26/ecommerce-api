namespace ECommerce.Application.Categories.DTOs;

public record CategoryDto(Guid Id, string Name, string? Description, int ProductCount);
