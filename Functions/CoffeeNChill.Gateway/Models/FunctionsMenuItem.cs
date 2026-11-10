namespace CoffeeNChill.Gateway.Models;

/// <summary>Menu item JSON as returned by the Functions app. Extra fields such as Timestamp and ETag are ignored.</summary>
public class FunctionsMenuItem
{
    public string PartitionKey { get; set; } = string.Empty;
    public string RowKey { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public double Price { get; set; }
    public bool IsAvailable { get; set; }
}