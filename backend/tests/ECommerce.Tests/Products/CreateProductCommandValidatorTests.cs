using ECommerce.Application.Products.Commands;
using FluentValidation.TestHelper;
using Xunit;

namespace ECommerce.Tests.Products;

public class CreateProductCommandValidatorTests
{
    private readonly CreateProductCommandValidator _validator = new();

    [Fact]
    public void Fails_WhenPriceIsZeroOrNegative()
    {
        var command = new CreateProductCommand("SKU-1", "Widget", "A widget", 0m, 10, Guid.NewGuid());

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Fact]
    public void Fails_WhenStockQuantityIsNegative()
    {
        var command = new CreateProductCommand("SKU-1", "Widget", "A widget", 9.99m, -1, Guid.NewGuid());

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.StockQuantity);
    }

    [Fact]
    public void Succeeds_ForAValidProduct()
    {
        var command = new CreateProductCommand("SKU-1", "Widget", "A widget", 9.99m, 10, Guid.NewGuid());

        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
