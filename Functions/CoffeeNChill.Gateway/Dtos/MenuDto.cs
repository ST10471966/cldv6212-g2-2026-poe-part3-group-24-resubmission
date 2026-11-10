using System.ComponentModel.DataAnnotations;

namespace CoffeeNChill.Gateway.Dtos;

/// <summary>A menu item as returned by the gateway.</summary>
public class MenuItemDto
{
    /// <summary>Menu category.</summary>
    /// <example>Hot Drinks</example>
    public string Category { get; init; } = string.Empty;

    /// <summary>Unique item SKU.</summary>
    /// <example>COF-001</example>
    public string Sku { get; init; } = string.Empty;

    /// <summary>Display name.</summary>
    /// <example>Espresso</example>
    public string Name { get; init; } = string.Empty;

    /// <summary>Short description.</summary>
    /// <example>Double shot espresso</example>
    public string Description { get; init; } = string.Empty;

    /// <summary>Price in rand.</summary>
    /// <example>25.00</example>
    public decimal Price { get; init; }

    /// <summary>Whether the item can currently be ordered.</summary>
    /// <example>true</example>
    public bool IsAvailable { get; init; }
}

/// <summary>Request body for adding a menu item.</summary>
public class CreateMenuItemRequest
{
    /// <summary>Menu category.</summary>
    /// <example>Hot Drinks</example>
    [Required, StringLength(50)]
    [RegularExpression(@"^[^/\\#?]+$", ErrorMessage = "Category cannot contain / \\ # or ?")]
    public string Category { get; set; } = string.Empty;

    /// <summary>Unique item SKU.</summary>
    /// <example>COF-001</example>
    [Required, StringLength(50)]
    [RegularExpression(@"^[^/\\#?]+$", ErrorMessage = "Sku cannot contain / \\ # or ?")]
    public string Sku { get; set; } = string.Empty;

    /// <summary>Display name.</summary>
    /// <example>Espresso</example>
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    /// <summary>Short description.</summary>
    /// <example>Double shot espresso</example>
    [StringLength(500)]
    public string? Description { get; set; }

    /// <summary>Price in rand.</summary>
    /// <example>25.00</example>
    [Range(0.01, 100000.0)]
    public decimal Price { get; set; }

    /// <summary>Whether the item can currently be ordered.</summary>
    /// <example>true</example>
    public bool IsAvailable { get; set; } = true;
}

/// <summary>Request body for a partial update. Send only the fields you want to change.</summary>
public class UpdateMenuItemRequest
{
    /// <example>Double Espresso</example>
    [StringLength(100)]
    public string? Name { get; set; }

    /// <example>Two shots, extra strong</example>
    [StringLength(500)]
    public string? Description { get; set; }

    /// <example>30.00</example>
    [Range(0.01, 100000.0)]
    public decimal? Price { get; set; }

    /// <example>false</example>
    public bool? IsAvailable { get; set; }
}