using ECommerce.Application.Payments.DTOs;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Application.Payments.Queries;

public record GetPaymentByOrderQuery(Guid OrderId, Guid? CustomerUserId) : IRequest<PaymentDto>;

public class GetPaymentByOrderQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<GetPaymentByOrderQuery, PaymentDto>
{
    public async Task<PaymentDto> Handle(GetPaymentByOrderQuery request, CancellationToken ct)
    {
        var query = unitOfWork.Payments.Query().Where(p => p.OrderId == request.OrderId);

        if (request.CustomerUserId is not null)
            query = query.Where(p => p.Order!.CustomerUserId == request.CustomerUserId);

        var payment = await query.OrderByDescending(p => p.CreatedAtUtc).FirstOrDefaultAsync(ct)
            ?? throw new NotFoundException(nameof(Payment), request.OrderId);

        return new PaymentDto(payment.Id, payment.OrderId, payment.Amount, payment.Status, payment.Provider,
            payment.IdempotencyKey, payment.ProviderReference, payment.FailureReason);
    }
}
