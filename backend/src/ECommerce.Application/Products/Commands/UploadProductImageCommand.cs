using ECommerce.Application.Common.Interfaces;
using ECommerce.Domain.Entities;
using ECommerce.Domain.Enums;
using ECommerce.Domain.Exceptions;
using ECommerce.Domain.Interfaces;
using MediatR;

namespace ECommerce.Application.Products.Commands;

/// <summary>Stream ownership: the caller (the controller, reading the multipart form file) is
/// responsible for disposing Content — this handler only reads from it.</summary>
public record UploadProductImageCommand(Guid ProductId, Stream Content, string FileName, string ContentType) : IRequest<string>;

public class UploadProductImageCommandHandler(IUnitOfWork unitOfWork, IBlobStorageService blobStorage, IAuditService auditService)
    : IRequestHandler<UploadProductImageCommand, string>
{
    public async Task<string> Handle(UploadProductImageCommand request, CancellationToken ct)
    {
        var product = await unitOfWork.Products.GetByIdAsync(request.ProductId, ct)
            ?? throw new NotFoundException(nameof(Product), request.ProductId);

        var previousImageUrl = product.ImageUrl;
        var imageUrl = await blobStorage.UploadProductImageAsync(request.Content, request.FileName, request.ContentType, ct);

        product.ImageUrl = imageUrl;
        unitOfWork.Products.Update(product);
        await unitOfWork.SaveChangesAsync(ct);

        if (!string.IsNullOrEmpty(previousImageUrl))
            await blobStorage.DeleteProductImageAsync(previousImageUrl, ct);

        await auditService.LogAsync(AuditAction.Update, nameof(Product), product.Id.ToString(),
            newValues: new { ImageUrl = imageUrl }, ct: ct);

        return imageUrl;
    }
}
