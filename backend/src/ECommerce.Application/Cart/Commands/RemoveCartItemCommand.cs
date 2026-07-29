using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Cart.Commands;

public record RemoveCartItemCommand(Guid CustomerUserId, Guid CartItemId) : IRequest;

public class RemoveCartItemCommandHandler(IUnitOfWork unitOfWork) : IRequestHandler<RemoveCartItemCommand>
{
    public async Task Handle(RemoveCartItemCommand request, CancellationToken ct)
    {
        var item = await unitOfWork.CartItems.Query()
            .Include(i => i.Cart)
            .FirstOrDefaultAsync(i => i.Id == request.CartItemId && i.Cart!.CustomerUserId == request.CustomerUserId, ct)
            ?? throw new NotFoundException(nameof(CartItem), request.CartItemId);

        unitOfWork.CartItems.Remove(item);
        await unitOfWork.SaveChangesAsync(ct);
    }
}
