using Azure;
using Azure.Data.Tables;

namespace CoffeeNChill.Gateway.Services;

/// <summary>Lets staff override an order's status by writing straight to the Orders table.</summary>
public class OrderStatusService(TableServiceClient tables)
{
    private readonly TableClient _table = tables.GetTableClient("Orders");
    private bool _ready;

    public async Task<OrderStatusDto> UpdateAsync(string orderId, string status)
    {
        if (!_ready)
        {
            await _table.CreateIfNotExistsAsync();
            _ready = true;
        }

        // Orders are partitioned by date, so look the order up by RowKey.
        TableEntity? match = null;
        await foreach (var entity in _table.QueryAsync<TableEntity>(TableClient.CreateQueryFilter($"RowKey eq {orderId}")))
        {
            match = entity;
            break;
        }
        if (match is null)
            throw new NotFoundException($"Order '{orderId}' not found.");

        // Merge touches only the Status column and leaves the rest of the order intact.
        var patch = new TableEntity(match.PartitionKey, match.RowKey) { ["Status"] = status };
        await _table.UpdateEntityAsync(patch, ETag.All, TableUpdateMode.Merge);

        return new OrderStatusDto(orderId, status);
    }
}
