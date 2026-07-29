using Asp.Versioning;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Products.Commands;
using ECommerce.Application.Products.DTOs;
using ECommerce.Application.Products.Queries;
using ECommerce.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/products")]
[EnableRateLimiting("api")]
public class ProductsController(ISender mediator) : ControllerBase
{
    /// <summary>GET is public — anonymous shoppers browse the catalog before signing in.
    /// activeOnly defaults true for anonymous/customer callers; Admin's product-management screen passes false.</summary>
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<PagedResult<ProductDto>>> GetProducts(
        [FromQuery] PaginationQuery pagination, [FromQuery] string? search, [FromQuery] Guid? categoryId,
        [FromQuery] decimal? minPrice, [FromQuery] decimal? maxPrice, [FromQuery] bool activeOnly = true,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetProductsQuery(pagination, search, categoryId, minPrice, maxPrice, activeOnly), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<ActionResult<ProductDto>> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProductByIdQuery(id), ct);
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ProductDto>> Create(CreateProductCommand command, CancellationToken ct)
    {
        var result = await mediator.Send(command, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id, version = "1.0" }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<ProductDto>> Update(Guid id, UpdateProductRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateProductCommand(id, request.Name, request.Description, request.Price,
            request.StockQuantity, request.CategoryId, request.IsActive), ct);
        return Ok(result);
    }

    /// <summary>POST /api/v1/products/{id}/image — multipart upload, stored in Azure Blob Storage (Azurite locally).</summary>
    [HttpPost("{id:guid}/image")]
    [Authorize(Roles = Roles.Admin)]
    [RequestSizeLimit(5 * 1024 * 1024)]
    public async Task<ActionResult<string>> UploadImage(Guid id, IFormFile file, CancellationToken ct)
    {
        if (file.Length == 0)
            return BadRequest(new { title = "An image file is required.", status = 400 });

        await using var stream = file.OpenReadStream();
        var imageUrl = await mediator.Send(new UploadProductImageCommand(id, stream, file.FileName, file.ContentType), ct);
        return Ok(new { imageUrl });
    }
}

public record UpdateProductRequest(string Name, string Description, decimal Price, int StockQuantity, Guid CategoryId, bool IsActive);
