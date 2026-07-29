namespace ECommerce.Domain.Enums;

public enum OrderStatus
{
    Pending,
    PaymentProcessing,
    Paid,
    PaymentFailed,
    Shipped,
    Delivered,
    Cancelled,
}
