using FluentValidation;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Payments.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Payments.Commands;

/// <summary>
/// The callback a real payment gateway invokes once it has settled a charge. Real gateways
/// deliver webhooks at-least-once (network retries, redelivery on a missed ack), so this must be
/// safe to call twice with the same IdempotencyKey: once the payment is in a terminal state
/// (Succeeded/Failed), a repeat call is a no-op that returns the already-settled result rather
/// than re-applying the outcome or throwing.
/// </summary>
public record ProcessPaymentWebhookCommand(string IdempotencyKey, bool Succeeded, string ProviderReference, string? FailureReason)
    : IRequest<PaymentDto>;

public class ProcessPaymentWebhookCommandValidator : AbstractValidator<ProcessPaymentWebhookCommand>
{
    public ProcessPaymentWebhookCommandValidator()
    {
        RuleFor(x => x.IdempotencyKey).NotEmpty();
        RuleFor(x => x.ProviderReference).NotEmpty();
    }
}

public class ProcessPaymentWebhookCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    : IRequestHandler<ProcessPaymentWebhookCommand, PaymentDto>
{
    public async Task<PaymentDto> Handle(ProcessPaymentWebhookCommand request, CancellationToken ct)
    {
        var payment = await unitOfWork.Payments.Query()
            .Include(p => p.Order)
            .FirstOrDefaultAsync(p => p.IdempotencyKey == request.IdempotencyKey, ct)
            ?? throw new NotFoundException(nameof(Payment), request.IdempotencyKey);

        if (payment.Status is PaymentStatus.Succeeded or PaymentStatus.Failed)
            return ToDto(payment);

        payment.Status = request.Succeeded ? PaymentStatus.Succeeded : PaymentStatus.Failed;
        payment.ProviderReference = request.ProviderReference;
        payment.FailureReason = request.Succeeded ? null : request.FailureReason;
        payment.CompletedAtUtc = DateTimeOffset.UtcNow;
        unitOfWork.Payments.Update(payment);

        payment.Order!.Status = request.Succeeded ? OrderStatus.Paid : OrderStatus.PaymentFailed;
        unitOfWork.Orders.Update(payment.Order);

        await unitOfWork.SaveChangesAsync(ct);

        await auditService.LogAsync(AuditAction.Update, nameof(Payment), payment.Id.ToString(),
            newValues: new { payment.Status, request.ProviderReference }, ct: ct);

        return ToDto(payment);
    }

    private static PaymentDto ToDto(Payment payment) => new(
        payment.Id, payment.OrderId, payment.Amount, payment.Status, payment.Provider,
        payment.IdempotencyKey, payment.ProviderReference, payment.FailureReason);
}
