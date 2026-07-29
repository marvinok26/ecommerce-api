using ECommerce.Domain.Entities;
using ECommerce.Domain.Interfaces;

namespace ECommerce.Infrastructure.Persistence.Repositories;

public class UnitOfWork(ApplicationDbContext context) : IUnitOfWork
{
    public IRepository<Category> Categories { get; } = new Repository<Category>(context);
    public IRepository<Product> Products { get; } = new Repository<Product>(context);
    public IRepository<Cart> Carts { get; } = new Repository<Cart>(context);
    public IRepository<CartItem> CartItems { get; } = new Repository<CartItem>(context);
    public IRepository<Order> Orders { get; } = new Repository<Order>(context);
    public IRepository<OrderItem> OrderItems { get; } = new Repository<OrderItem>(context);
    public IRepository<Payment> Payments { get; } = new Repository<Payment>(context);
    public IRepository<AuditLog> AuditLogs { get; } = new Repository<AuditLog>(context);

    public Task<int> SaveChangesAsync(CancellationToken ct = default) => context.SaveChangesAsync(ct);
}
