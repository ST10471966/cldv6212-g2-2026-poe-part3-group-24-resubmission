using Azure.Storage.Blobs;

namespace CoffeeNChill.Gateway.Services;

/// <summary>Deletes staff documents directly from Blob Storage (Part 2 has no delete Function).</summary>
public class DocumentStorageService(BlobServiceClient blobs)
{
    public async Task DeleteAsync(string fileName, CancellationToken ct = default)
    {
        var container = blobs.GetBlobContainerClient("staff-docs");
        await container.CreateIfNotExistsAsync(cancellationToken: ct);

        var result = await container.DeleteBlobIfExistsAsync(fileName, cancellationToken: ct);
        if (!result.Value)
            throw new NotFoundException($"File '{fileName}' not found.");
    }
}
