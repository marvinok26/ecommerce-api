using ECommerce.Application.Common.Interfaces;
using ECommerce.Application.Payments.Commands;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Infrastructure.Persistence.Repositories;
using ECommerce.Tests.Common;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;

namespace ECommerce.Tests.Payments;

public class ProcessPaymentWebhookCommandHandlerTests
{
    [Fact]
    public async Task Handle_SettlesASuccessfulPayment_AndMarksTheOrderPaid()
    {
        using var db = TestDbContextFactory.Create();
        var order = new Order { OrderNumber = "ORD-1", CustomerUserId = Guid.NewGuid(), Total = 20m };
        order.Payments.Add(new Payment { Amount = 20m, Status = PaymentStatus.Pending, IdempotencyKey = "key-1" });
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var handler = new ProcessPaymentWebhookCommandHandler(new UnitOfWork(db), Mock.Of<IAuditService>());

        var result = await handler.Handle(new ProcessPaymentWebhookCommand("key-1", true, "provider-ref-1", null), CancellationToken.None);

        result.Status.Should().Be(PaymentStatus.Succeeded);
        result.ProviderReference.Should().Be("provider-ref-1");

        var updatedOrder = await db.Orders.FirstAsync(o => o.Id == order.Id);
        updatedOrder.Status.Should().Be(OrderStatus.Paid);
    }

    [Fact]
    public async Task Handle_MarksTheOrderPaymentFailed_WhenTheGatewayReportsFailure()
    {
        using var db = TestDbContextFactory.Create();
        var order = new Order { OrderNumber = "ORD-2", CustomerUserId = Guid.NewGuid(), Total = 20m };
        order.Payments.Add(new Payment { Amount = 20m, Status = PaymentStatus.Pending, IdempotencyKey = "key-2" });
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var handler = new ProcessPaymentWebhookCommandHandler(new UnitOfWork(db), Mock.Of<IAuditService>());

        var result = await handler.Handle(new ProcessPaymentWebhookCommand("key-2", false, "provider-ref-2", "Card declined"), CancellationToken.None);

        result.Status.Should().Be(PaymentStatus.Failed);
        result.FailureReason.Should().Be("Card declined");

        var updatedOrder = await db.Orders.FirstAsync(o => o.Id == order.Id);
        updatedOrder.Status.Should().Be(OrderStatus.PaymentFailed);
    }

    [Fact]
    public async Task Handle_IsIdempotent_WhenTheSameWebhookIsDeliveredTwice()
    {
        // Real gateways deliver webhooks at-least-once; a retried delivery for an already-settled
        // payment must be a no-op, not a chance to flip the outcome or re-charge side effects.
        using var db = TestDbContextFactory.Create();
        var order = new Order { OrderNumber = "ORD-3", CustomerUserId = Guid.NewGuid(), Total = 20m };
        order.Payments.Add(new Payment { Amount = 20m, Status = PaymentStatus.Pending, IdempotencyKey = "key-3" });
        db.Orders.Add(order);
        await db.SaveChangesAsync();

        var handler = new ProcessPaymentWebhookCommandHandler(new UnitOfWork(db), Mock.Of<IAuditService>());

        var first = await handler.Handle(new ProcessPaymentWebhookCommand("key-3", true, "provider-ref-3", null), CancellationToken.None);
        // A retried delivery might even carry a contradictory outcome (network redelivery of a
        // stale attempt) — it must still not override the already-settled result.
        var second = await handler.Handle(new ProcessPaymentWebhookCommand("key-3", false, "provider-ref-3-retry", "should be ignored"), CancellationToken.None);

        first.Status.Should().Be(PaymentStatus.Succeeded);
        second.Status.Should().Be(PaymentStatus.Succeeded);
        second.ProviderReference.Should().Be("provider-ref-3");

        var updatedOrder = await db.Orders.FirstAsync(o => o.Id == order.Id);
        updatedOrder.Status.Should().Be(OrderStatus.Paid);
    }

    [Fact]
    public async Task Handle_Throws_WhenIdempotencyKeyIsUnknown()
    {
        using var db = TestDbContextFactory.Create();
        var handler = new ProcessPaymentWebhookCommandHandler(new UnitOfWork(db), Mock.Of<IAuditService>());

        var act = () => handler.Handle(new ProcessPaymentWebhookCommand("no-such-key", true, "ref", null), CancellationToken.None);

        await act.Should().ThrowAsync<NotFoundException>();
    }
}
