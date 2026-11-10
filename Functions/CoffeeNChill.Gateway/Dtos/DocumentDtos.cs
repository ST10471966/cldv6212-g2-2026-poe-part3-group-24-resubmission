namespace CoffeeNChill.Gateway.Dtos;

/// <summary>Details of a stored staff document.</summary>
public class StaffDocumentDto
{
    /// <example>barista-recipes.pdf</example>
    public string FileName { get; init; } = string.Empty;

    /// <summary>File size in bytes.</summary>
    /// <example>245678</example>
    public long SizeBytes { get; init; }

    public DateTimeOffset? LastModified { get; init; }
}
