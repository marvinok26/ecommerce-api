using FluentValidation;
using ECommerce.Application.Categories.DTOs;
using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Categories.Commands;

public record CreateCategoryCommand(string Name, string? Description) : IRequest<CategoryDto>;

public class CreateCategoryCommandValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryCommandValidator()
    {
        RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
        RuleFor(x => x.Description).MaximumLength(1000);
    }
}

public class CreateCategoryCommandHandler(IUnitOfWork unitOfWork, IAuditService auditService)
    : IRequestHandler<CreateCategoryCommand, CategoryDto>
{
    public async Task<CategoryDto> Handle(CreateCategoryCommand request, CancellationToken ct)
    {
        var exists = await unitOfWork.Categories.Query().AnyAsync(c => c.Name == request.Name, ct);
        if (exists)
            throw new DomainException($"A category named '{request.Name}' already exists.");

        var category = new Category { Name = request.Name, Description = request.Description };
        await unitOfWork.Categories.AddAsync(category, ct);
        await unitOfWork.SaveChangesAsync(ct);

        await auditService.LogAsync(AuditAction.Create, nameof(Category), category.Id.ToString(),
            newValues: new { category.Name, category.Description }, ct: ct);

        return new CategoryDto(category.Id, category.Name, category.Description, 0);
    }
}
