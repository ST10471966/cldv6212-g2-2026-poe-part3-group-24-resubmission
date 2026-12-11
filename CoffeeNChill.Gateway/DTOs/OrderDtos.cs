namespace CoffeeNChill.Gateway.DTOs;

/// <summary>A new order. OrderId is optional; the gateway generates one when omitted.</summary>
public class PlaceOrderRequestDto
{
    [StringLength(50), RegularExpression(@"^[^/\\#?]*$", ErrorMessage = "OrderId cannot contain / \\ # ?")] public string? OrderId { get; init; }
    [Required, StringLength(100)] public string CustomerName { get; init; } = string.Empty;
    [Required, MinLength(1)] public List<string> SelectedItemSKUs { get; init; } = new();
    [Range(0.01, 100000)] public decimal TotalPrice { get; init; }
}

public record PlaceOrderResponseDto(string Message, string OrderId, string Status, DateTimeOffset? OrderTimestamp);

public record OrderDto(
    string OrderId,
    string OrderDate,
    string CustomerName,
    List<string> SelectedItemSKUs,
    double TotalPrice,
    DateTimeOffset OrderTimestamp,
    string Status);

public class UpdateOrderStatusRequestDto
{
    [Required, StringLength(50)] public string OrderId { get; init; } = string.Empty;
    [Required, RegularExpression("^(Received|Preparing|Ready|Collected)$", ErrorMessage = "Status must be Received, Preparing, Ready or Collected.")] public string Status { get; init; } = string.Empty;
}

public record OrderStatusDto(string OrderId, string Status);
