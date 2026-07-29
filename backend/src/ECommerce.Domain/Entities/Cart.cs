using ECommerce.Domain.Common;

namespace ECommerce.Domain.Entities;

/// <summary>One cart per customer, created lazily on first add-to-cart.</summary>
public class Cart : BaseEntity
{
    public Guid CustomerUserId { get; set; }

    public ICollection<CartItem> Items { get; set; } = [];
}
