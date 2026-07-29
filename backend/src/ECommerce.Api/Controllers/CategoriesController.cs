using Asp.Versioning;
using ECommerce.Application.Categories.Commands;
using ECommerce.Application.Categories.DTOs;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/categories")]
[EnableRateLimiting("api")]
public class CategoriesController(ISender mediator) : ControllerBase
{
    /// <summary>GET is public — the storefront lists categories before a visitor signs in.</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<CategoryDto>>> GetCategories(
        [FromQuery] PaginationQuery pagination, [FromQuery] string? search, CancellationToken ct)
    {
        var result = await mediator.Send(new Application.Categories.Queries.GetCategoriesQuery(pagination, search), ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<CategoryDto>> Create(CreateCategoryCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetCategories), new { version = "1.0" }, result);
    }
}
