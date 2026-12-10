namespace CoffeeNChill.Gateway.DTOs;

public record DocumentInfoDto(string FileName, long? SizeBytes, DateTimeOffset? LastModified);

public record UploadDocumentResponseDto(string FileName, string Message);

/// <summary>Multipart form carrying the file to upload.</summary>
public class UploadDocumentRequest
{
    /// <summary>The document to store (max 20 MB).</summary>
    [Required]
    public IFormFile File { get; set; } = default!;
}
