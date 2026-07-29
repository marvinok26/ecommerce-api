using FluentValidation;
using ECommerce.Application.Cart.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Cart.Commands;

public record UpdateCartItemCommand(Guid CustomerUserId, Guid CartItemId, int Quantity) : IRequest<CartDto>;

public class UpdateCartItemCommandValidator : AbstractValidator<UpdateCartItemCommand>
{
    public UpdateCartItemCommandValidator()
    {
        RuleFor(x => x.Quantity).GreaterThan(0);
    }
}

public class UpdateCartItemCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<UpdateCartItemCommand, CartDto>
{
    public async Task<CartDto> Handle(UpdateCartItemCommand request, CancellationToken ct)
    {
        var item = await unitOfWork.CartItems.Query()
            .Include(i => i.Cart)
            .Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.Id == request.CartItemId && i.Cart!.CustomerUserId == request.CustomerUserId, ct)
            ?? throw new NotFoundException(nameof(CartItem), request.CartItemId);

        if (request.Quantity > item.Product!.StockQuantity)
            throw new DomainException($"Only {item.Product.StockQuantity} unit(s) of '{item.Product.Name}' are in stock.");

        item.Quantity = request.Quantity;
        unitOfWork.CartItems.Update(item);
        await unitOfWork.SaveChangesAsync(ct);

        return await AddCartItemCommandHandler.LoadCartDtoAsync(unitOfWork, item.CartId, ct);
    }
}
