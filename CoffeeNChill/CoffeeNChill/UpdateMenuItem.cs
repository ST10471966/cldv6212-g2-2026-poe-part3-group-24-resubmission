using Azure;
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
    public class UpdateMenuItem
    {
        private readonly ILogger<UpdateMenuItem> _logger;
        private readonly TableServiceClient _tableServiceClient;

        public UpdateMenuItem(ILogger<UpdateMenuItem> logger, TableServiceClient tableServiceClient)
        {
            _logger = logger;
            _tableServiceClient = tableServiceClient;
        }

        [Function("UpdateMenuItem")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "put", Route = "menu/{category}/{id}")] HttpRequestData req,
            string category, string id)
        {
            var tableClient = _tableServiceClient.GetTableClient("MenuItems");

            MenuItem existing;
            try
            {
                var result = await tableClient.GetEntityAsync<MenuItem>(category, id);
                existing = result.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteStringAsync($"No menu item found for category '{category}' with id '{id}'.");
                return notFound;
            }

            string body = await new StreamReader(req.Body).ReadToEndAsync();
            using var doc = JsonDocument.Parse(body);
            var root = doc.RootElement;

            if (root.TryGetProperty("price", out var priceEl))
                existing.Price = priceEl.GetDouble();

            if (root.TryGetProperty("isAvailable", out var availEl))
                existing.IsAvailable = availEl.GetBoolean();

            if (root.TryGetProperty("name", out var nameEl))
                existing.Name = nameEl.GetString() ?? existing.Name;

            if (root.TryGetProperty("description", out var descEl))
                existing.Description = descEl.GetString() ?? existing.Description;

            await tableClient.UpdateEntityAsync(existing, existing.ETag, TableUpdateMode.Replace);

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(existing);
            return response;
        }
    }
}
