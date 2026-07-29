using ECommerce.Application.Products.DTOs;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Products.Queries;

public record GetProductByIdQuery(Guid Id) : IRequest<ProductDto>;

public class GetProductByIdQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetProductByIdQuery, ProductDto>
{
    public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken ct)
    {
        var product = await unitOfWork.Products.Query().Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.Id == request.Id, ct)
            ?? throw new NotFoundException(nameof(Domain.Entities.Product), request.Id);

        return new ProductDto(product.Id, product.Sku, product.Name, product.Description, product.Price,
            product.StockQuantity, product.ImageUrl, product.IsActive, product.CategoryId, product.Category!.Name);
    }
}
