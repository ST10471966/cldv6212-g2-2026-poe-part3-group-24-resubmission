using Azure.Data.Tables;
using CoffeeNChill.Models;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;
using Azure.Storage.Blobs;

namespace CoffeeNChill.Functions
{
    public class CreateMenuItem
    {
        private readonly ILogger<CreateMenuItem> _logger;
        private readonly TableServiceClient _tableServiceClient;

        public CreateMenuItem(ILogger<CreateMenuItem> logger, TableServiceClient tableServiceClient)
        {
            _logger = logger;
            _tableServiceClient = tableServiceClient;
        }

        [Function("CreateMenuItem")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "menu")] HttpRequestData req)
        {
            string body = await new StreamReader(req.Body).ReadToEndAsync();
            MenuItem? item;

            try
            {
                item = JsonSerializer.Deserialize<MenuItem>(body, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
            }
            catch (JsonException)
            {
                var badReq = req.CreateResponse(HttpStatusCode.BadRequest);
                await badReq.WriteStringAsync("Invalid JSON body.");
                return badReq;
            }

            if (item is null || string.IsNullOrWhiteSpace(item.PartitionKey) || string.IsNullOrWhiteSpace(item.RowKey))
            {
                var badReq = req.CreateResponse(HttpStatusCode.BadRequest);
                await badReq.WriteStringAsync("PartitionKey (category) and RowKey (SKU) are required.");
                return badReq;
            }

            var tableClient = _tableServiceClient.GetTableClient("MenuItems");
            await tableClient.AddEntityAsync(item);

            var response = req.CreateResponse(HttpStatusCode.Created);
            await response.WriteAsJsonAsync(item);
            return response;
        }
    }
}