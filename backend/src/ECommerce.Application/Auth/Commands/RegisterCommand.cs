using FluentValidation;
using ECommerce.Application.Auth.DTOs;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using MediatR;

namespace ECommerce.Application.Auth.Commands;

/// <summary>Self-registration is restricted to the Customer role; the Admin account is seeded, not registered.</summary>
public record RegisterCommand(string Email, string FullName, string Password) : IRequest<UserProfileDto>;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(256);
        RuleFor(x => x.FullName)
            .NotEmpty()
            .Length(2, 50)
            .Matches("^[A-Za-z\\s-]+$").WithMessage("Full name may only contain letters, spaces and hyphens.");
        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(10)
            .Matches("[A-Z]").WithMessage("Password must contain an uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain a lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain a digit.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain a special character.");
    }
}

public class RegisterCommandHandler(IIdentityService identityService) : IRequestHandler<RegisterCommand, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(RegisterCommand request, CancellationToken ct)
    {
        var existing = await identityService.FindByEmailAsync(request.Email, ct);
        if (existing is not null)
            throw new DomainException("An account with this email already exists.");

        var result = await identityService.CreateUserAsync(request.Email, request.FullName, request.Password, Roles.Customer, ct);
        if (!result.Succeeded)
            throw new DomainException(string.Join(" ", result.Errors));

        var user = await identityService.FindByIdAsync(result.UserId!.Value, ct)
            ?? throw new NotFoundException("User", result.UserId!.Value);

        return new UserProfileDto(user.Id, user.Email, user.FullName, user.Roles);
    }
}
