using ECommerce.Application.Payments.Commands;
using FluentValidation.TestHelper;
using Xunit;

namespace ECommerce.Tests.Payments;

public class ProcessPaymentWebhookCommandValidatorTests
{
    private readonly ProcessPaymentWebhookCommandValidator _validator = new();

    [Fact]
    public void Fails_WhenIdempotencyKeyIsEmpty()
    {
        var command = new ProcessPaymentWebhookCommand("", true, "ref-1", null);

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.IdempotencyKey);
    }

    [Fact]
    public void Fails_WhenProviderReferenceIsEmpty()
    {
        var command = new ProcessPaymentWebhookCommand("key-1", true, "", null);

        var result = _validator.TestValidate(command);
        result.ShouldHaveValidationErrorFor(x => x.ProviderReference);
    }

    [Fact]
    public void Succeeds_ForACompleteWebhookPayload()
    {
        var command = new ProcessPaymentWebhookCommand("key-1", true, "ref-1", null);

        var result = _validator.TestValidate(command);
        result.ShouldNotHaveAnyValidationErrors();
    }
}
