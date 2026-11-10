using System.Net;
using Azure.Storage.Blobs;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace CoffeeNChill.Functions
{
    public class ListStaffDocuments
    {
        private readonly ILogger<ListStaffDocuments> _logger;
        private readonly BlobServiceClient _blobServiceClient;

        public ListStaffDocuments(ILogger<ListStaffDocuments> logger, BlobServiceClient blobServiceClient)
        {
            _logger = logger;
            _blobServiceClient = blobServiceClient;
        }

        [Function("ListStaffDocuments")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "documents")] HttpRequestData req)
        {
            var containerClient = _blobServiceClient.GetBlobContainerClient("staff-docs");
            var files = new List<object>();

            await foreach (var blob in containerClient.GetBlobsAsync())
            {
                files.Add(new
                {
                    FileName = blob.Name,
                    SizeBytes = blob.Properties.ContentLength,
                    LastModified = blob.Properties.LastModified
                });
            }

            var response = req.CreateResponse(HttpStatusCode.OK);
            await response.WriteAsJsonAsync(files);
            return response;
        }
    }
}
