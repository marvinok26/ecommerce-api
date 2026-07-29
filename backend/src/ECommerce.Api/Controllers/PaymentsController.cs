using System.Security.Claims;
using Asp.Versioning;
using ECommerce.Application.Payments.Commands;
using ECommerce.Application.Payments.DTOs;
using ECommerce.Application.Payments.Queries;
using ECommerce.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/payments")]
[EnableRateLimiting("api")]
public class PaymentsController(ISender mediator, IConfiguration configuration) : ControllerBase
{
    [HttpGet("by-order/{orderId:guid}")]
    [Authorize]
    public async Task<ActionResult<PaymentDto>> GetByOrder(Guid orderId, CancellationToken ct)
    {
        var scopedCustomerId = User.IsInRole(Roles.Admin) ? null : (Guid?)Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var result = await mediator.Send(new GetPaymentByOrderQuery(orderId, scopedCustomerId), ct);
        return Ok(result);
    }

    /// <summary>
    /// POST /api/v1/payments/webhook — the callback a real payment gateway calls once it has
    /// settled a charge. Authenticated by a shared secret header (the standard mechanism for
    /// gateway webhooks, e.g. Stripe's signing secret) rather than a user JWT, since the caller is
    /// the payment provider's server, not a signed-in user. Rate-limited separately from normal API
    /// traffic and safe to call more than once for the same IdempotencyKey (see the handler).
    /// </summary>
    [HttpPost("webhook")]
    [AllowAnonymous]
    [EnableRateLimiting("webhook")]
    public async Task<ActionResult<PaymentDto>> Webhook(PaymentWebhookRequest request, CancellationToken ct)
    {
        var expectedSecret = configuration["PaymentWebhook:Secret"];
        if (string.IsNullOrEmpty(expectedSecret) || Request.Headers["X-Webhook-Secret"] != expectedSecret)
            return Unauthorized(new { title = "Invalid webhook secret.", status = 401 });

        var result = await mediator.Send(new ProcessPaymentWebhookCommand(
            request.IdempotencyKey, request.Succeeded, request.ProviderReference, request.FailureReason), ct);
        return Ok(result);
    }
}

public record PaymentWebhookRequest(string IdempotencyKey, bool Succeeded, string ProviderReference, string? FailureReason);
