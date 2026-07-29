using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Orders.Commands;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Infrastructure.Persistence;
using ECommerce.Infrastructure.Persistence.Repositories;
using ECommerce.Tests.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace ECommerce.Tests.Orders;

public class CreateOrderCommandHandlerTests
{
    private static async Task<(UnitOfWork UnitOfWork, Category Category, Product Product, Guid CustomerId)> SeedAsync(
        ApplicationDbContext db, int stock = 5, int cartQuantity = 2)
    {
        var category = new Category { Name = "Electronics" };
        var product = new Product { Sku = "SKU-1", Name = "Headphones", Description = "Wireless", Price = 10m, StockQuantity = stock, CategoryId = category.Id, Category = category };
        var customerId = Guid.NewGuid();
        var cart = new Cart { CustomerUserId = customerId };
        cart.Items.Add(new CartItem { ProductId = product.Id, Product = product, Quantity = cartQuantity, Cart = cart });

        db.Categories.Add(category);
        db.Products.Add(product);
        db.Carts.Add(cart);
        await db.SaveChangesAsync();

        return (new UnitOfWork(db), category, product, customerId);
    }

    [Fact]
    public async Task Handle_CreatesOrderFromCart_DecrementsStock_AndClearsCart()
    {
        using var db = TestDbContextFactory.Create();
        var (unitOfWork, _, product, customerId) = await SeedAsync(db, stock: 5, cartQuantity: 2);
        var handler = new CreateOrderCommandHandler(unitOfWork, Mock.Of<IAuditService>());

        var result = await handler.Handle(
            new CreateOrderCommand(customerId, "Jane Doe", "+254700000000", "123 Main St", null, "Nairobi"),
            CancellationToken.None);

        result.Total.Should().Be(20m);
        result.Items.Should().ContainSingle(i => i.ProductId == product.Id && i.Quantity == 2 && i.UnitPrice == 10m);

        var updatedProduct = await db.Products.FirstAsync(p => p.Id == product.Id);
        updatedProduct.StockQuantity.Should().Be(3);

        var remainingCartItems = await db.CartItems.CountAsync();
        remainingCartItems.Should().Be(0);
    }

    [Fact]
    public async Task Handle_Throws_WhenCartIsEmpty()
    {
        using var db = TestDbContextFactory.Create();
        var unitOfWork = new UnitOfWork(db);
        var handler = new CreateOrderCommandHandler(unitOfWork, Mock.Of<IAuditService>());

        var act = () => handler.Handle(
            new CreateOrderCommand(Guid.NewGuid(), "Jane Doe", "+254700000000", "123 Main St", null, "Nairobi"),
            CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>().WithMessage("*cart is empty*");
    }

    [Fact]
    public async Task Handle_Throws_WhenRequestedQuantityExceedsStock()
    {
        using var db = TestDbContextFactory.Create();
        var (unitOfWork, _, _, customerId) = await SeedAsync(db, stock: 1, cartQuantity: 2);
        var handler = new CreateOrderCommandHandler(unitOfWork, Mock.Of<IAuditService>());

        var act = () => handler.Handle(
            new CreateOrderCommand(customerId, "Jane Doe", "+254700000000", "123 Main St", null, "Nairobi"),
            CancellationToken.None);

        await act.Should().ThrowAsync<DomainException>().WithMessage("*in stock*");
    }
}
