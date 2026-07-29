using ECommerce.Application.Categories.DTOs;
using ECommerce.Application.Common.Extensions;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Categories.Queries;

public record GetCategoriesQuery(PaginationQuery Pagination, string? Search) : IRequest<PagedResult<CategoryDto>>;

public class GetCategoriesQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCategoriesQuery, PagedResult<CategoryDto>>
{
    private static readonly IReadOnlyDictionary<string, string> SortableFields = new Dictionary<string, string>
    {
        ["name"] = nameof(Domain.Entities.Category.Name),
    };

    public async Task<PagedResult<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken ct)
    {
        var query = unitOfWork.Categories.Query().Include(c => c.Products).AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
            query = query.Where(c => c.Name.Contains(request.Search));

        return await query.ToPagedResultAsync(
            request.Pagination,
            c => new CategoryDto(c.Id, c.Name, c.Description, c.Products.Count(p => !p.IsDeleted)),
            SortableFields,
            defaultSortField: nameof(Domain.Entities.Category.Name),
            ct);
    }
}
