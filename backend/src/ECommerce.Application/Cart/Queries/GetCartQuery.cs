using ECommerce.Application.Cart.DTOs;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Cart.Queries;

public record GetCartQuery(Guid CustomerUserId) : IRequest<CartDto>;

public class GetCartQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetCartQuery, CartDto>
{
    public async Task<CartDto> Handle(GetCartQuery request, CancellationToken ct)
    {
        var cart = await unitOfWork.Carts.Query()
            .Include(c => c.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.CustomerUserId == request.CustomerUserId, ct);

        if (cart is null)
            return new CartDto(Guid.Empty, [], 0);

        var items = cart.Items
            .Select(i => new CartItemDto(
                i.Id, i.ProductId, i.Product!.Name, i.Product.ImageUrl, i.Product.Price,
                i.Quantity, i.Product.Price * i.Quantity, i.Product.StockQuantity))
            .ToList();

        return new CartDto(cart.Id, items, items.Sum(i => i.LineTotal));
    }
}
