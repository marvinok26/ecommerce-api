using System.Security.Claims;
using Asp.Versioning;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Orders.Commands;
using ECommerce.Application.Orders.DTOs;
using ECommerce.Application.Orders.Queries;
using ECommerce.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Api.Controllers;

/// <summary>Access is scoped per role: a Customer only ever sees their own orders (resolved
/// server-side from their JWT claim, never trusted from a query param); Admin sees every order.</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/orders")]
[Authorize]
[EnableRateLimiting("api")]
public class OrdersController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<OrderDto>>> GetOrders(
        [FromQuery] PaginationQuery pagination, [FromQuery] OrderStatus? status, CancellationToken ct)
    {
        var scopedCustomerId = User.IsInRole(Roles.Admin) ? null : (Guid?)CurrentUserId;
        var result = await mediator.Send(new GetOrdersQuery(pagination, scopedCustomerId, status), ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OrderDto>> GetById(Guid id, CancellationToken ct)
    {
        var scopedCustomerId = User.IsInRole(Roles.Admin) ? null : (Guid?)CurrentUserId;
        var result = await mediator.Send(new GetOrderByIdQuery(id, scopedCustomerId), ct);
        return Ok(result);
    }

    /// <summary>POST checkout — turns the caller's current cart into an Order + a Pending Payment.</summary>
    [HttpPost]
    public async Task<ActionResult<OrderDto>> Create(CreateOrderRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateOrderCommand(
            CurrentUserId, request.ShippingFullName, request.ShippingPhone,
            request.ShippingAddressLine1, request.ShippingAddressLine2, request.ShippingCity), ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id, version = "1.0" }, result);
    }

    /// <summary>PATCH order status — Admin-only fulfillment step (Shipped/Delivered/Cancelled).</summary>
    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = Roles.Admin)]
    public async Task<ActionResult<OrderDto>> UpdateStatus(Guid id, UpdateOrderStatusRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateOrderStatusCommand(id, request.Status), ct);
        return Ok(result);
    }

    private Guid CurrentUserId => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}

public record CreateOrderRequest(string ShippingFullName, string ShippingPhone, string ShippingAddressLine1, string? ShippingAddressLine2, string ShippingCity);
public record UpdateOrderStatusRequest(OrderStatus Status);
