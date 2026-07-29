using ECommerce.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ECommerce.Infrastructure.Persistence.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
{
    public void Configure(EntityTypeBuilder<Payment> builder)
    {
        builder.Property(p => p.Amount).HasColumnType("decimal(12,2)");
        builder.Property(p => p.IdempotencyKey).HasMaxLength(100).IsRequired();
        // Enforces exactly-once settlement even if the provider's webhook retries the same key.
        builder.HasIndex(p => p.IdempotencyKey).IsUnique();
    }
}
