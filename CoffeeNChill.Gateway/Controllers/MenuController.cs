namespace CoffeeNChill.Gateway.Controllers;

/// <summary>Menu management. Reading is public; changes need an Admin or Staff token.</summary>
[ApiController]
[Route("api/menu")]
[Produces("application/json")]
public class MenuController(FunctionsApiClient functions) : ControllerBase
{
    /// <summary>Returns the full menu.</summary>
    [HttpGet, AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<MenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<IEnumerable<MenuItemDto>>> GetAll(CancellationToken ct)
        => Ok(await functions.GetMenuAsync(null, ct));

    /// <summary>Returns the menu items in one category, for example "Hot Drinks".</summary>
    [HttpGet("category/{category}"), AllowAnonymous]
    [ProducesResponseType(typeof(IEnumerable<MenuItemDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status502BadGateway)]
    public async Task<ActionResult<IEnumerable<MenuItemDto>>> GetByCategory(string category, CancellationToken ct)
        => Ok(await functions.GetMenuAsync(category, ct));

    /// <summary>Adds a menu item (Admin or Staff).</summary>
    [HttpPost, Authorize(Roles = Roles.Privileged)]
    [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<MenuItemDto>> Create(CreateMenuItemRequestDto request, CancellationToken ct)
    {
        var item = await functions.CreateMenuItemAsync(request, ct);
        return CreatedAtAction(nameof(GetByCategory), new { category = item.Category }, item);
    }

    /// <summary>Updates price, availability, name or description of a menu item (Admin or Staff).</summary>
    [HttpPut("{category}/{sku}"), Authorize(Roles = Roles.Privileged)]
    [ProducesResponseType(typeof(MenuItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MenuItemDto>> Update(string category, string sku, UpdateMenuItemRequestDto request, CancellationToken ct)
        => Ok(await functions.UpdateMenuItemAsync(category, sku, request, ct));

    /// <summary>Removes a menu item (Admin or Staff).</summary>
    [HttpDelete("{category}/{sku}"), Authorize(Roles = Roles.Privileged)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string category, string sku, CancellationToken ct)
    {
        await functions.DeleteMenuItemAsync(category, sku, ct);
        return NoContent();
    }
}
