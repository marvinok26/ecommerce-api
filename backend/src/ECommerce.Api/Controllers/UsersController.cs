using Asp.Versioning;
using ECommerce.Application.Common.Models;
using ECommerce.Application.Users.Commands;
using ECommerce.Application.Users.DTOs;
using ECommerce.Application.Users.Queries;
using ECommerce.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/users")]
[Authorize(Roles = Roles.Admin)]
[EnableRateLimiting("api")]
public class UsersController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<UserSummaryDto>>> GetUsers(
        [FromQuery] PaginationQuery pagination, [FromQuery] string? search, [FromQuery] string? role, CancellationToken ct)
    {
        var result = await mediator.Send(new GetUsersQuery(pagination, search, role), ct);
        return Ok(result);
    }

    [HttpPatch("{id:guid}/lockout")]
    public async Task<IActionResult> SetLockout(Guid id, [FromBody] SetLockoutRequest request, CancellationToken ct)
    {
        await mediator.Send(new SetUserLockoutCommand(id, request.Locked), ct);
        return NoContent();
    }
}

public record SetLockoutRequest(bool Locked);
