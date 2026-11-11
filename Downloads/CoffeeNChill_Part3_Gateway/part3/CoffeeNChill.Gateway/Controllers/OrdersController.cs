namespace CoffeeNChill.Gateway.Controllers;

/// <summary>Order placement and tracking. Customers do not need to log in; status overrides need Admin or Staff.</summary>
[ApiController]
[Route("api/orders")]
[Produces("application/json")]
public class OrdersController(FunctionsApiClient functions, OrderStatusService statuses) : ControllerBase
{
    /// <summary>Places an order on the processing queue.</summary>
    /// <remarks>Returns 202 Accepted. A background Function then moves the order through Preparing, Ready and Collected.</remarks>
    [HttpPost("queue"), AllowAnonymous]
    [ProducesResponseType(typeof(PlaceOrderResponseDto), StatusCodes.Status202Accepted)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<PlaceOrderResponseDto>> Place(PlaceOrderRequestDto request, CancellationToken ct)
        => Accepted(await functions.PlaceOrderAsync(request, ct));

    /// <summary>Returns an order and its current status.</summary>
    [HttpGet("{orderId}"), AllowAnonymous]
    [ProducesResponseType(typeof(OrderDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderDto>> Get(string orderId, CancellationToken ct)
        => Ok(await functions.GetOrderAsync(orderId, ct));

    /// <summary>Overrides an order's status (Admin or Staff). Writes directly to the Orders table.</summary>
    [HttpPut("status"), Authorize(Roles = Roles.Privileged)]
    [ProducesResponseType(typeof(OrderStatusDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<OrderStatusDto>> UpdateStatus(UpdateOrderStatusRequestDto request)
        => Ok(await statuses.UpdateAsync(request.OrderId.Trim(), request.Status));
}
