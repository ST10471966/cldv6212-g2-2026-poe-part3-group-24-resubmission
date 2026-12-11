namespace CoffeeNChill.Gateway.DTOs;

/// <summary>A menu item as exposed by the gateway (table keys are hidden behind Category and Sku).</summary>
public record MenuItemDto(string Category, string Sku, string Name, string Description, double Price, bool IsAvailable);

public class CreateMenuItemRequestDto
{
    [Required, StringLength(60), RegularExpression(@"^[^/\\#?]+$", ErrorMessage = "Category cannot contain / \\ # ?")] public string Category { get; init; } = string.Empty;
    [Required, StringLength(30), RegularExpression(@"^[^/\\#?]+$", ErrorMessage = "Sku cannot contain / \\ # ?")] public string Sku { get; init; } = string.Empty;
    [Required, StringLength(100)] public string Name { get; init; } = string.Empty;
    [StringLength(500)] public string? Description { get; init; }
    [Range(0.01, 10000)] public double Price { get; init; }
    public bool IsAvailable { get; init; } = true;
}

/// <summary>Partial update: send only the fields that change.</summary>
public class UpdateMenuItemRequestDto
{
    [StringLength(100)] public string? Name { get; init; }
    [StringLength(500)] public string? Description { get; init; }
    [Range(0.01, 10000)] public double? Price { get; init; }
    public bool? IsAvailable { get; init; }
}
