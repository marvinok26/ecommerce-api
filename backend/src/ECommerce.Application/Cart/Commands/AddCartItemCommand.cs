using FluentValidation;
using ECommerce.Application.Cart.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Cart.Commands;

public record AddCartItemCommand(Guid CustomerUserId, Guid ProductId, int Quantity) : IRequest<CartDto>;

public class AddCartItemCommandValidator : AbstractValidator<AddCartItemCommand>
{
    public AddCartItemCommandValidator()
    {
        RuleFor(x => x.ProductId).NotEmpty();
        RuleFor(x => x.Quantity).GreaterThan(0);
    }
}

public class AddCartItemCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<AddCartItemCommand, CartDto>
{
    public async Task<CartDto> Handle(AddCartItemCommand request, CancellationToken ct)
    {
        var product = await unitOfWork.Products.Query().FirstOrDefaultAsync(p => p.Id == request.ProductId && p.IsActive, ct)
            ?? throw new NotFoundException(nameof(Product), request.ProductId);

        var cart = await unitOfWork.Carts.Query()
            .Include(c => c.Items)
            .FirstOrDefaultAsync(c => c.CustomerUserId == request.CustomerUserId, ct);

        if (cart is null)
        {
            cart = new Domain.Entities.Cart { CustomerUserId = request.CustomerUserId };
            await unitOfWork.Carts.AddAsync(cart, ct);
            await unitOfWork.SaveChangesAsync(ct);
        }

        var existingItem = cart.Items.FirstOrDefault(i => i.ProductId == request.ProductId);
        var requestedQuantity = (existingItem?.Quantity ?? 0) + request.Quantity;

        if (requestedQuantity > product.StockQuantity)
            throw new DomainException($"Only {product.StockQuantity} unit(s) of '{product.Name}' are in stock.");

        if (existingItem is not null)
        {
            existingItem.Quantity = requestedQuantity;
            unitOfWork.CartItems.Update(existingItem);
        }
        else
        {
            await unitOfWork.CartItems.AddAsync(new CartItem { CartId = cart.Id, ProductId = request.ProductId, Quantity = request.Quantity }, ct);
        }

        await unitOfWork.SaveChangesAsync(ct);

        return await LoadCartDtoAsync(unitOfWork, cart.Id, ct);
    }

    internal static async Task<CartDto> LoadCartDtoAsync(IUnitOfWork unitOfWork, Guid cartId, CancellationToken ct)
    {
        var cart = await unitOfWork.Carts.Query()
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstAsync(c => c.Id == cartId, ct);

        var items = cart.Items
            .Select(i => new CartItemDto(
                i.Id, i.ProductId, i.Product!.Name, i.Product.ImageUrl, i.Product.Price,
                i.Quantity, i.Product.Price * i.Quantity, i.Product.StockQuantity))
            .ToList();

        return new CartDto(cart.Id, items, items.Sum(i => i.LineTotal));
    }
}
