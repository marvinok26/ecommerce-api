namespace ECommerce.Application.Common.Interfaces;

/// <summary>Wraps Azure Blob Storage (Azurite locally, real Azure Storage in production) so
/// Application-layer handlers never depend on the Azure SDK directly.</summary>
public interface IBlobStorageService
{
    Task<string> UploadProductImageAsync(Stream content, string fileName, string contentType, CancellationToken ct = default);
    Task DeleteProductImageAsync(string imageUrl, CancellationToken ct = default);
}
