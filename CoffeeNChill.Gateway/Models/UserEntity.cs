using Azure;
using Azure.Data.Tables;

namespace CoffeeNChill.Gateway.Models;

/// <summary>Row in the Users Azure Table. PartitionKey = Role, RowKey = Email.</summary>
public class UserEntity : ITableEntity
{
    public string PartitionKey { get; set; } = default!;
    public string RowKey { get; set; } = default!;

    public string PasswordHash { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public DateTimeOffset CreatedDate { get; set; }

    public DateTimeOffset? Timestamp { get; set; }
    public ETag ETag { get; set; }
}
