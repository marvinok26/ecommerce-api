using Azure.Storage.Blobs;
using ECommerce.Application.Common.Interfaces;
using Microsoft.Extensions.Options;

namespace ECommerce.Infrastructure.Services;

/// <summary>
/// Thin wrapper around Azure.Storage.Blobs. Backed by Azurite (the official local Azure Storage
/// emulator) in dev/Docker via BlobStorageSettings.ConnectionString — swapping in a real Azure
/// Storage connection string is the only change needed to move to production.
/// </summary>
public class BlobStorageService : IBlobStorageService
{
    private readonly BlobContainerClient _container;
    private readonly string _publicBaseUrl;

    public BlobStorageService(IOptions<BlobStorageSettings> options)
    {
        var settings = options.Value;
        _publicBaseUrl = settings.PublicBaseUrl.TrimEnd('/');
        var serviceClient = new BlobServiceClient(settings.ConnectionString);
        _container = serviceClient.GetBlobContainerClient(settings.ContainerName);
    }

    public async Task<string> UploadProductImageAsync(Stream content, string fileName, string contentType, CancellationToken ct = default)
    {
        await _container.CreateIfNotExistsAsync(Azure.Storage.Blobs.Models.PublicAccessType.Blob, cancellationToken: ct);

        var blobName = $"{Guid.NewGuid()}{Path.GetExtension(fileName)}";
        var blobClient = _container.GetBlobClient(blobName);

        await blobClient.UploadAsync(content, new Azure.Storage.Blobs.Models.BlobHttpHeaders { ContentType = contentType }, cancellationToken: ct);

        return $"{_publicBaseUrl}/{_container.Name}/{blobName}";
    }

    public async Task DeleteProductImageAsync(string imageUrl, CancellationToken ct = default)
    {
        var blobName = imageUrl.Split('/').LastOrDefault();
        if (string.IsNullOrEmpty(blobName)) return;

        await _container.GetBlobClient(blobName).DeleteIfExistsAsync(cancellationToken: ct);
    }
}
