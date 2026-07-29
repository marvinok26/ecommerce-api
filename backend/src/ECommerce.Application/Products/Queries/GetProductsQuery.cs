using ECommerce.Application.Common.Extensions;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Products.DTOs;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Products.Queries;

/// <summary>
/// activeOnly defaults to true so the public storefront never lists a product an Admin has
/// deactivated; Admin's own product-management screen passes false to see everything.
/// </summary>
public record GetProductsQuery(
    PaginationQuery Pagination,
    string? Search,
    Guid? CategoryId,
    decimal? MinPrice,
    decimal? MaxPrice,
    bool ActiveOnly = true) : IRequest<PagedResult<ProductDto>>;

public class GetProductsQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetProductsQuery, PagedResult<ProductDto>>
{
    private static readonly IReadOnlyDictionary<string, string> SortableFields = new Dictionary<string, string>
    {
        ["name"] = nameof(Domain.Entities.Product.Name),
        ["price"] = nameof(Domain.Entities.Product.Price),
        ["stockquantity"] = nameof(Domain.Entities.Product.StockQuantity),
        ["createdat"] = nameof(Domain.Entities.Product.CreatedAtUtc),
    };

    public async Task<PagedResult<ProductDto>> Handle(GetProductsQuery request, CancellationToken ct)
    {
        var query = unitOfWork.Products.Query().Include(p => p.Category).AsQueryable();

        if (request.ActiveOnly) query = query.Where(p => p.IsActive);
        if (request.CategoryId is not null) query = query.Where(p => p.CategoryId == request.CategoryId);
        if (request.MinPrice is not null) query = query.Where(p => p.Price >= request.MinPrice);
        if (request.MaxPrice is not null) query = query.Where(p => p.Price <= request.MaxPrice);
        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(p => p.Name.Contains(request.Search) || p.Description.Contains(request.Search));

        return await query.ToPagedResultAsync(
            request.Pagination,
            p => new ProductDto(p.Id, p.Sku, p.Name, p.Description, p.Price, p.StockQuantity, p.ImageUrl, p.IsActive, p.CategoryId, p.Category!.Name),
            SortableFields,
            defaultSortField: nameof(Domain.Entities.Product.Name),
            ct);
    }
}
