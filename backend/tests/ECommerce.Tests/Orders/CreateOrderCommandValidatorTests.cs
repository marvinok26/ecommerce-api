using ECommerce.Application.Orders.Commands;
using FluentValidation.TestHelper;
using Xunit;

namespace ECommerce.Tests.Orders;

public class CreateOrderCommandValidatorTests
{
    private readonly CreateOrderCommandValidator _validator = new();

    [Fact]
    public void Fails_WhenShippingPhoneIsNotE164()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(), "Jane Doe", "0700000000", "123 Main St", null, "Nairobi");

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.ShippingPhone);
    }

    [Fact]
    public void Fails_WhenShippingAddressLine1IsEmpty()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(), "Jane Doe", "+254700000000", "", null, "Nairobi");

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.ShippingAddressLine1);
    }

    [Fact]
    public void Succeeds_ForAValidShippingAddress()
    {
        var command = new CreateOrderCommand(Guid.NewGuid(), "Jane Doe", "+254700000000", "123 Main St", "Apt 4", "Nairobi");

        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
