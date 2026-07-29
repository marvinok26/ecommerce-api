namespace ECommerce.Infrastructure.Services;

public class BlobStorageSettings
{
    public const string SectionName = "BlobStorage";

    /// <summary>Azurite's well-known local emulator connection string in dev/Docker; a real Azure
    /// Storage connection string in production — the app code never knows the difference.</summary>
    public string ConnectionString { get; set; } = string.Empty;
    public string ContainerName { get; set; } = "product-images";

    /// <summary>Public base URL used to build the ImageUrl returned to clients — differs from the
    /// connection string's internal Docker-network host when running behind Azurite.</summary>
    public string PublicBaseUrl { get; set; } = string.Empty;
}
