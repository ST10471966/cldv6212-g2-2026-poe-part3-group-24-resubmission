using System.Net;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Net.Http.Headers;

namespace CoffeeNChill.Functions
{
    public class UploadStaffDocument
    {
        private readonly ILogger<UploadStaffDocument> _logger;
        private readonly BlobServiceClient _blobServiceClient;

        public UploadStaffDocument(ILogger<UploadStaffDocument> logger, BlobServiceClient blobServiceClient)
        {
            _logger = logger;
            _blobServiceClient = blobServiceClient;
        }

        [Function("UploadStaffDocument")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "documents/upload")] HttpRequestData req)
        {
            if (!req.Headers.TryGetValues("Content-Type", out var contentTypeValues))
            {
                var bad = req.CreateResponse(HttpStatusCode.BadRequest);
                await bad.WriteStringAsync("Content-Type header is required.");
                return bad;
            }

            var contentType = contentTypeValues.First();
            var boundary = HeaderUtilities.RemoveQuotes(
                MediaTypeHeaderValue.Parse(contentType).Boundary).Value;

            var reader = new MultipartReader(boundary, req.Body);
            var section = await reader.ReadNextSectionAsync();

            while (section != null)
            {
                var disposition = section.GetContentDispositionHeader();
                if (disposition != null && disposition.IsFileDisposition())
                {
                    var fileName = disposition.FileName.Value ?? "unnamed-file";
                    var containerClient = _blobServiceClient.GetBlobContainerClient("staff-docs");
                    var blobClient = containerClient.GetBlobClient(fileName);

                    await blobClient.UploadAsync(section.Body, overwrite: true);

                    var response = req.CreateResponse(HttpStatusCode.Created);
                    await response.WriteStringAsync($"Uploaded '{fileName}' to staff-docs.");
                    return response;
                }
                section = await reader.ReadNextSectionAsync();
            }

            var noFile = req.CreateResponse(HttpStatusCode.BadRequest);
            await noFile.WriteStringAsync("No file found in the request body.");
            return noFile;
        }
    }
}