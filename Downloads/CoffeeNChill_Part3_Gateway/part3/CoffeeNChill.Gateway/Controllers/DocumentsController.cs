namespace CoffeeNChill.Gateway.Controllers;

/// <summary>Operational documents in Blob Storage. Admin or Staff only.</summary>
[ApiController]
[Route("api/documents")]
[Produces("application/json")]
[Authorize(Roles = Roles.Privileged)]
public class DocumentsController(FunctionsApiClient functions, DocumentStorageService storage) : ControllerBase
{
    /// <summary>Lists all stored documents.</summary>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<DocumentInfoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<DocumentInfoDto>>> List(CancellationToken ct)
        => Ok(await functions.ListDocumentsAsync(ct));

    /// <summary>Downloads a document.</summary>
    [HttpGet("{fileName}")]
    [Produces("application/octet-stream")]
    [ProducesResponseType(typeof(FileResult), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Download(string fileName, CancellationToken ct)
    {
        var safeName = Path.GetFileName(fileName);
        var response = await functions.DownloadDocumentAsync(safeName, ct);
        HttpContext.Response.RegisterForDispose(response);

        var stream = await response.Content.ReadAsStreamAsync(ct);
        var contentType = response.Content.Headers.ContentType?.ToString() ?? "application/octet-stream";
        return File(stream, contentType, safeName);
    }

    /// <summary>Uploads a document (multipart/form-data, max 20 MB).</summary>
    [HttpPost]
    [Consumes("multipart/form-data")]
    [RequestSizeLimit(20_000_000)]
    [RequestFormLimits(MultipartBodyLengthLimit = 20_000_000)]
    [ProducesResponseType(typeof(UploadDocumentResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UploadDocumentResponseDto>> Upload([FromForm] UploadDocumentRequest request, CancellationToken ct)
    {
        var result = await functions.UploadDocumentAsync(request.File, ct);
        return Created($"/api/documents/{Uri.EscapeDataString(result.FileName)}", result);
    }

    /// <summary>Deletes a document. Goes straight to Blob Storage.</summary>
    [HttpDelete("{fileName}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string fileName, CancellationToken ct)
    {
        await storage.DeleteAsync(Path.GetFileName(fileName), ct);
        return NoContent();
    }
}
