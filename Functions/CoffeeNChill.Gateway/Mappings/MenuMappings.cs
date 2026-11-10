using CoffeeNChill.Gateway.Dtos;
using CoffeeNChill.Gateway.Models;

namespace CoffeeNChill.Gateway.Mappings;

public static class MenuMappings
{
    /// <summary>Storage model to public DTO.</summary>
    public static MenuItemDto ToDto(this FunctionsMenuItem item) => new()
    {
        Category = item.PartitionKey,
        Sku = item.RowKey,
        Name = item.Name,
        Description = item.Description,
        Price = (decimal)item.Price,
        IsAvailable = item.IsAvailable
    };

    /// <summary>Create request to the JSON body the Functions app expects.</summary>
    public static object ToFunctionsBody(this CreateMenuItemRequest r) => new
    {
        partitionKey = r.Category,
        rowKey = r.Sku,
        name = r.Name,
        description = r.Description ?? string.Empty,
        price = (double)r.Price,
        isAvailable = r.IsAvailable
    };

    /// <summary>
    /// Update request to a body containing only the supplied fields. The Functions app reads
    /// these property names case-sensitively, so they must stay exactly as written.
    /// </summary>
    public static Dictionary<string, object> ToFunctionsBody(this UpdateMenuItemRequest r)
    {
        var body = new Dictionary<string, object>();
        if (r.Name is not null) body["name"] = r.Name;
        if (r.Description is not null) body["description"] = r.Description;
        if (r.Price is not null) body["price"] = (double)r.Price.Value;
        if (r.IsAvailable is not null) body["isAvailable"] = r.IsAvailable.Value;
        return body;
    }
}