using Asp.Versioning;
using ECommerce.Application.AuditLogs.DTOs;
using ECommerce.Application.AuditLogs.Queries;
using ECommerce.Application.Common.Models;
using ECommerce.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace ECommerce.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/audit-logs")]
[Authorize(Roles = Roles.Admin)]
[EnableRateLimiting("api")]
public class AuditLogsController(ISender mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<AuditLogDto>>> GetAuditLogs(
        [FromQuery] PaginationQuery pagination,
        [FromQuery] Domain.Enums.AuditAction? action,
        [FromQuery] Guid? userId,
        [FromQuery] DateTimeOffset? fromUtc,
        [FromQuery] DateTimeOffset? toUtc,
        CancellationToken ct)
    {
        var result = await mediator.Send(new GetAuditLogsQuery(pagination, action, userId, fromUtc, toUtc), ct);
        return Ok(result);
    }
}
