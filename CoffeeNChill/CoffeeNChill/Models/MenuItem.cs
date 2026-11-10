using Azure;
using Azure.Data.Tables;
using System;
using System.Collections.Generic;
using System.Text;
using Azure.Storage.Blobs;

namespace CoffeeNChill.Models
{
    internal class MenuItem : ITableEntity
    {
        // PartitionKey = Category (e.g. "Hot Drinks")
        public string PartitionKey { get; set; } = default!;

        // RowKey = unique SKU (e.g. "COF-001")
        public string RowKey { get; set; } = default!;

        public string Name { get; set; } = default!;
        public string Description { get; set; } = default!;
        public double Price { get; set; }
        public bool IsAvailable { get; set; }

        // Required by ITableEntity - Azure Table Storage manages these automatically
        public DateTimeOffset? Timestamp { get; set; }
        public ETag ETag { get; set; }
    }
}
