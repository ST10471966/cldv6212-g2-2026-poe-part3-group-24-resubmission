namespace CoffeeNChill.Gateway.DTOs;

/// <summary>A menu item as exposed by the gateway (table keys are hidden behind Category and Sku).</summary>
public record MenuItemDto(string Category, string Sku, string Name, string Description, double Price, bool IsAvailable);

public record CreateMenuItemRequestDto(
    [property: Required, StringLength(60), RegularExpression(@"^[^/\\#?]+$", ErrorMessage = "Category cannot contain / \\ # ?")] string Category,
    [property: Required, StringLength(30), RegularExpression(@"^[^/\\#?]+$", ErrorMessage = "Sku cannot contain / \\ # ?")] string Sku,
    [property: Required, StringLength(100)] string Name,
    [property: StringLength(500)] string? Description,
    [property: Range(0.01, 10000)] double Price,
    bool IsAvailable = true);

/// <summary>Partial update: send only the fields that change.</summary>
public record UpdateMenuItemRequestDto(
    [property: StringLength(100)] string? Name,
    [property: StringLength(500)] string? Description,
    [property: Range(0.01, 10000)] double? Price,
    bool? IsAvailable);
