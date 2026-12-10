namespace CoffeeNChill.Gateway.DTOs;

/// <summary>A new order. OrderId is optional; the gateway generates one when omitted.</summary>
public record PlaceOrderRequestDto(
    [property: StringLength(50), RegularExpression(@"^[^/\\#?]*$", ErrorMessage = "OrderId cannot contain / \\ # ?")] string? OrderId,
    [property: Required, StringLength(100)] string CustomerName,
    [property: Required, MinLength(1)] List<string> SelectedItemSKUs,
    [property: Range(0.01, 100000)] decimal TotalPrice);

public record PlaceOrderResponseDto(string Message, string OrderId, string Status, DateTimeOffset? OrderTimestamp);

public record OrderDto(
    string OrderId,
    string OrderDate,
    string CustomerName,
    List<string> SelectedItemSKUs,
    double TotalPrice,
    DateTimeOffset OrderTimestamp,
    string Status);

public record UpdateOrderStatusRequestDto(
    [property: Required, StringLength(50)] string OrderId,
    [property: Required, RegularExpression("^(Received|Preparing|Ready|Collected)$", ErrorMessage = "Status must be Received, Preparing, Ready or Collected.")] string Status);

public record OrderStatusDto(string OrderId, string Status);
