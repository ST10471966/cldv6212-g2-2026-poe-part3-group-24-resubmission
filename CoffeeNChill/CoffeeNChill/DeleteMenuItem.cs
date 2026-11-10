using System.Net;
using Azure;
using Azure.Data.Tables;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Azure.Storage.Blobs;

namespace CoffeeNChill.Functions
{
    public class DeleteMenuItem
    {
        private readonly ILogger<DeleteMenuItem> _logger;
        private readonly TableServiceClient _tableServiceClient;

        public DeleteMenuItem(ILogger<DeleteMenuItem> logger, TableServiceClient tableServiceClient)
        {
            _logger = logger;
            _tableServiceClient = tableServiceClient;
        }

        [Function("DeleteMenuItem")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "delete", Route = "menu/{category}/{id}")] HttpRequestData req,
            string category, string id)
        {
            try
            {
                var tableClient = _tableServiceClient.GetTableClient("MenuItems");
                await tableClient.DeleteEntityAsync(category, id);
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                var notFound = req.CreateResponse(HttpStatusCode.NotFound);
                await notFound.WriteStringAsync($"No menu item found for category '{category}' with id '{id}'.");
                return notFound;
            }

            var response = req.CreateResponse(HttpStatusCode.NoContent);
            return response;
        }
    }
}