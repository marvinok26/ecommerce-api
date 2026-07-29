using ECommerce.Domain.Enums;

namespace ECommerce.Application.Payments.DTOs;

public record PaymentDto(
    Guid Id,
    Guid OrderId,
    decimal Amount,
    PaymentStatus Status,
    string Provider,
    string IdempotencyKey,
    string? ProviderReference,
    string? FailureReason);
