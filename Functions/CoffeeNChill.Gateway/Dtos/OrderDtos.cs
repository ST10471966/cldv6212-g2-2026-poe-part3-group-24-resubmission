using System.ComponentModel.DataAnnotations;

namespace CoffeeNChill.Gateway.Dtos;

/// <summary>Request body for placing an order.</summary>
public class PlaceOrderRequest : IValidatableObject
{
    /// <summary>Unique order reference.</summary>
    /// <example>ORD-2026-8801</example>
    [Required, StringLength(50)]
    [RegularExpression(@"^[^/\\#?]+$", ErrorMessage = "OrderId cannot contain / \\ # or ?")]
    public string OrderId { get; set; } = string.Empty;

    /// <summary>Name of the customer.</summary>
    /// <example>Jane Smith</example>
    [Required, StringLength(100)]
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>SKUs of the items ordered (at least one).</summary>
    /// <example>["COF-001", "PAS-104"]</example>
    [MinLength(1, ErrorMessage = "At least one item SKU is required.")]
    public List<string> SelectedItemSKUs { get; set; } = new();

    /// <summary>Total price of the order in rand.</summary>
    /// <example>65.00</example>
    [Range(0.01, 100000.0)]
    public decimal TotalPrice { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (SelectedItemSKUs.Any(string.IsNullOrWhiteSpace))
            yield return new ValidationResult("Item SKUs cannot be blank.", new[] { nameof(SelectedItemSKUs) });
    }
}

/// <summary>Confirmation that an order was accepted onto the queue.</summary>
public class OrderQueuedDto
{
    /// <example>Order placed on queue successfully</example>
    public string Message { get; init; } = string.Empty;

    /// <example>ORD-2026-8801</example>
    public string OrderId { get; init; } = string.Empty;

    /// <example>Queued</example>
    public string Status { get; init; } = string.Empty;

    /// <summary>Server-generated time the order was queued.</summary>
    public DateTimeOffset OrderTimestamp { get; init; }
}

/// <summary>An order and its current preparation status.</summary>
public class OrderDto
{
    /// <example>ORD-2026-8801</example>
    public string OrderId { get; init; } = string.Empty;

    /// <example>2026-10-12</example>
    public string OrderDate { get; init; } = string.Empty;

    /// <example>Jane Smith</example>
    public string CustomerName { get; init; } = string.Empty;

    public List<string> SelectedItemSKUs { get; init; } = new();

    /// <example>65.00</example>
    public decimal TotalPrice { get; init; }

    public DateTimeOffset OrderTimestamp { get; init; }

    /// <summary>Received, Preparing, Ready or Collected.</summary>
    /// <example>Preparing</example>
    public string Status { get; init; } = string.Empty;
}

/// <summary>Request body for staff to change an order's status.</summary>
public class UpdateOrderStatusRequest
{
    /// <example>ORD-2026-8801</example>
    [Required]
    public string OrderId { get; set; } = string.Empty;

    /// <summary>New status.</summary>
    /// <example>Ready</example>
    [Required]
    [AllowedValues("Received", "Preparing", "Ready", "Collected")]
    public string Status { get; set; } = string.Empty;
}