using ECommerce.Domain.Common;
using ECommerce.Domain.Enums;

namespace ECommerce.Domain.Entities;

/// <summary>
/// IdempotencyKey makes the provider webhook safe to retry: the same key arriving twice (a real
/// gateway's at-least-once delivery guarantee) must settle the payment exactly once, never twice.
/// </summary>
public class Payment : BaseEntity
{
    public Guid OrderId { get; set; }
    public Order? Order { get; set; }

    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    public string Provider { get; set; } = "MockGateway";
    public string IdempotencyKey { get; set; } = string.Empty;
    public string? ProviderReference { get; set; }
    public string? FailureReason { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
}
