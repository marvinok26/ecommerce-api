using System.Security.Claims;
using Asp.Versioning;
using ECommerce.Application.Cart.Commands;
using ECommerce.Application.Cart.DTOs;
using ECommerce.Application.Cart.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/cart")]
[Authorize]
[EnableRateLimiting("api")]
public class CartController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CartDto>> GetCart(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCartQuery(CurrentUserId), ct);
        return Ok(result);
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartDto>> AddItem(AddCartItemRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new AddCartItemCommand(CurrentUserId, request.ProductId, request.Quantity), ct);
        return Ok(result);
    }

    [HttpPatch("items/{cartItemId:guid}")]
    public async Task<ActionResult<CartDto>> UpdateItem(Guid cartItemId, UpdateCartItemRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateCartItemCommand(CurrentUserId, cartItemId, request.Quantity), ct);
        return Ok(result);
    }

    [HttpDelete("items/{cartItemId:guid}")]
    public async Task<IActionResult> RemoveItem(Guid cartItemId, CancellationToken ct)
    {
        await mediator.Send(new RemoveCartItemCommand(CurrentUserId, cartItemId), ct);
        return NoContent();
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}

public record AddCartItemRequest(Guid ProductId, int Quantity);
public record UpdateCartItemRequest(int Quantity);
