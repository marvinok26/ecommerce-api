using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

/// <summary>Product name and price are snapshotted at order time — a later price change or product
/// rename must never alter what a historical order shows the customer paid.</summary>
public class OrderItem : BaseEntity
{
    public Guid OrderId { get; set; }
    public Order? Order { get; set; }

    public Guid ProductId { get; set; }
    public Product? Product { get; set; }

    public string ProductNameSnapshot { get; set; } = string.Empty;
    public decimal UnitPriceSnapshot { get; set; }
    public int Quantity { get; set; }
    public decimal LineTotal { get; set; }
}
