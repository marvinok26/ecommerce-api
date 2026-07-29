using FluentValidation;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Products.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Products.Commands;

public record CreateProductCommand(
    string Sku,
    string Name,
    string Description,
    decimal Price,
    int StockQuantity,
    Guid CategoryId) : IRequest<ProductDto>;

public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
{
    public CreateProductCommandValidator()
    {
        RuleFor(x => x.Sku).NotEmpty().MaximumLength(30);
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).NotEmpty().MaximumLength(4000);
        RuleFor(x => x.Price).GreaterThan(0);
        RuleFor(x => x.StockQuantity).GreaterThanOrEqualTo(0);
        RuleFor(x => x.CategoryId).NotEmpty();
    }
}

public class CreateProductCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    : IRequestHandler<CreateProductCommand, ProductDto>
{
    public async Task<ProductDto> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var category = await unitOfWork.Categories.GetByIdAsync(request.CategoryId, ct)
            ?? throw new NotFoundException(nameof(Category), request.CategoryId);

        if (await unitOfWork.Products.Query().AnyAsync(p => p.Sku == request.Sku, ct))
            throw new DomainException($"SKU '{request.Sku}' is already in use.");

        var product = new Product
        {
            Sku = request.Sku,
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            StockQuantity = request.StockQuantity,
            CategoryId = request.CategoryId
        };

        await unitOfWork.Products.AddAsync(product, ct);
        await unitOfWork.SaveChangesAsync(ct);

        // A plain projection, not the tracked entity — avoids EF relationship-fixup JSON cycles
        // (Product -> Category -> Products -> ...) if a raw entity were ever passed here instead.
        await auditService.LogAsync(AuditAction.Create, nameof(Product), product.Id.ToString(),
            newValues: new { product.Sku, product.Name, product.Price, product.StockQuantity }, ct: ct);

        return new ProductDto(product.Id, product.Sku, product.Name, product.Description, product.Price,
            product.StockQuantity, product.ImageUrl, product.IsActive, category.Id, category.Name);
    }
}
