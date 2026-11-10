using System;
using System.Collections.Generic;
using System.Text;

namespace CoffeeNChill.Functions.Models
{
    public class Order
    {
        public string OrderId { get; set; } = default!;
        public string CustomerName { get; set; } = default!;
        public List<string> SelectedItemSKUs { get; set; } = new();
        public decimal TotalPrice { get; set; }
        public DateTime OrderTimestamp { get; set; }
    }
}
