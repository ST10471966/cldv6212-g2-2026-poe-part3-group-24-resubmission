using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CoffeeNChill.Gateway.Services;

/// <summary>
/// Typed HttpClient for the Part 2 Azure Functions app. Maps between the gateway's DTOs and the
/// Functions' request/response shapes, and turns upstream failures into <see cref="UpstreamException"/>.
/// </summary>
public class FunctionsApiClient(HttpClient http)
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    private sealed record UpstreamMenuItem(
        string PartitionKey, string RowKey, string? Name, string? Description, double Price, bool IsAvailable);

    private static string Esc(string value) => Uri.EscapeDataString(value);

    private static MenuItemDto ToDto(UpstreamMenuItem m) =>
        new(m.PartitionKey, m.RowKey, m.Name ?? "", m.Description ?? "", m.Price, m.IsAvailable);

    // ---------------- Menu ----------------

    public async Task<List<MenuItemDto>> GetMenuAsync(string? category, CancellationToken ct)
    {
        var url = category is null ? "menu" : $"menu/category/{Esc(category)}";
        using var res = await http.GetAsync(url, ct);
        await EnsureSuccessAsync(res, ct);

        var items = await res.Content.ReadFromJsonAsync<List<UpstreamMenuItem>>(Json, ct) ?? [];
        return items.Select(ToDto).ToList();
    }

    public async Task<MenuItemDto> CreateMenuItemAsync(CreateMenuItemRequestDto r, CancellationToken ct)
    {
        // The Function would answer a duplicate with a 500, so check first and return a clean 409.
        var existing = await GetMenuAsync(r.Category, ct);
        if (existing.Any(i => i.Sku == r.Sku))
            throw new ConflictException($"Menu item '{r.Sku}' already exists in '{r.Category}'.");

        var payload = new
        {
            partitionKey = r.Category,
            rowKey = r.Sku,
            name = r.Name,
            description = r.Description ?? "",
            price = r.Price,
            isAvailable = r.IsAvailable
        };
        using var res = await http.PostAsJsonAsync("menu", payload, Json, ct);
        await EnsureSuccessAsync(res, ct);

        var created = await res.Content.ReadFromJsonAsync<UpstreamMenuItem>(Json, ct)
                      ?? throw new UpstreamException(502, "Empty response from menu service.");
        return ToDto(created);
    }

    public async Task<MenuItemDto> UpdateMenuItemAsync(string category, string sku, UpdateMenuItemRequestDto r, CancellationToken ct)
    {
        if (r.Name is null && r.Description is null && r.Price is null && r.IsAvailable is null)
            throw new AppValidationException("Provide at least one field to update.");

        // Null fields are omitted from the JSON, so the Function leaves them unchanged.
        var payload = new { name = r.Name, description = r.Description, price = r.Price, isAvailable = r.IsAvailable };
        using var res = await http.PutAsJsonAsync($"menu/{Esc(category)}/{Esc(sku)}", payload, Json, ct);
        if (res.StatusCode == HttpStatusCode.NotFound)
            throw new NotFoundException($"Menu item '{sku}' not found in '{category}'.");
        await EnsureSuccessAsync(res, ct);

        var updated = await res.Content.ReadFromJsonAsync<UpstreamMenuItem>(Json, ct)
                      ?? throw new UpstreamException(502, "Empty response from menu service.");
        return ToDto(updated);
    }

    public async Task DeleteMenuItemAsync(string category, string sku, CancellationToken ct)
    {
        using var res = await http.DeleteAsync($"menu/{Esc(category)}/{Esc(sku)}", ct);
        if (res.StatusCode == HttpStatusCode.NotFound)
            throw new NotFoundException($"Menu item '{sku}' not found in '{category}'.");
        await EnsureSuccessAsync(res, ct);
    }

    // ---------------- Orders ----------------

    public async Task<PlaceOrderResponseDto> PlaceOrderAsync(PlaceOrderRequestDto r, CancellationToken ct)
    {
        var skus = r.SelectedItemSKUs.Select(s => s?.Trim()).ToList();
        if (skus.Any(string.IsNullOrWhiteSpace))
            throw new AppValidationException("SelectedItemSKUs cannot contain empty values.");

        var orderId = string.IsNullOrWhiteSpace(r.OrderId)
            ? $"ORD-{DateTime.UtcNow:yyyyMMdd}-{Random.Shared.Next(100000, 999999)}"
            : r.OrderId.Trim();

        var payload = new
        {
            orderId,
            customerName = r.CustomerName.Trim(),
            selectedItemSKUs = skus,
            totalPrice = r.TotalPrice
        };
        using var res = await http.PostAsJsonAsync("orders/queue", payload, Json, ct);
        await EnsureSuccessAsync(res, ct);

        return await res.Content.ReadFromJsonAsync<PlaceOrderResponseDto>(Json, ct)
               ?? throw new UpstreamException(502, "Empty response from order service.");
    }

    public async Task<OrderDto> GetOrderAsync(string orderId, CancellationToken ct)
    {
        using var res = await http.GetAsync($"orders/{Esc(orderId)}", ct);
        if (res.StatusCode == HttpStatusCode.NotFound)
            throw new NotFoundException($"Order '{orderId}' not found.");
        await EnsureSuccessAsync(res, ct);

        return await res.Content.ReadFromJsonAsync<OrderDto>(Json, ct)
               ?? throw new UpstreamException(502, "Empty response from order service.");
    }

    // ---------------- Documents ----------------

    public async Task<List<DocumentInfoDto>> ListDocumentsAsync(CancellationToken ct)
    {
        using var res = await http.GetAsync("documents", ct);
        await EnsureSuccessAsync(res, ct);
        return await res.Content.ReadFromJsonAsync<List<DocumentInfoDto>>(Json, ct) ?? [];
    }

    public async Task<UploadDocumentResponseDto> UploadDocumentAsync(IFormFile file, CancellationToken ct)
    {
        var fileName = Path.GetFileName(file.FileName);
        if (string.IsNullOrWhiteSpace(fileName))
            throw new AppValidationException("The uploaded file must have a name.");
        if (file.Length == 0)
            throw new AppValidationException("The uploaded file is empty.");

        await using var stream = file.OpenReadStream();
        using var content = new MultipartFormDataContent();
        var fileContent = new StreamContent(stream);
        fileContent.Headers.ContentType =
            MediaTypeHeaderValue.TryParse(file.ContentType, out var ct2)
                ? ct2
                : new MediaTypeHeaderValue("application/octet-stream");
        content.Add(fileContent, "file", fileName);

        using var res = await http.PostAsync("documents/upload", content, ct);
        await EnsureSuccessAsync(res, ct);

        return new UploadDocumentResponseDto(fileName, $"Uploaded '{fileName}' to staff-docs.");
    }

    /// <summary>Returns the open response so the caller can stream it; the caller must dispose it.</summary>
    public async Task<HttpResponseMessage> DownloadDocumentAsync(string fileName, CancellationToken ct)
    {
        var res = await http.GetAsync($"documents/download/{Esc(fileName)}", HttpCompletionOption.ResponseHeadersRead, ct);
        try
        {
            if (res.StatusCode == HttpStatusCode.NotFound)
                throw new NotFoundException($"File '{fileName}' not found.");
            await EnsureSuccessAsync(res, ct);
            return res;
        }
        catch
        {
            res.Dispose();
            throw;
        }
    }

    // ---------------- Helpers ----------------

    private static async Task EnsureSuccessAsync(HttpResponseMessage res, CancellationToken ct)
    {
        if (res.IsSuccessStatusCode) return;
        var body = await res.Content.ReadAsStringAsync(ct);
        throw new UpstreamException((int)res.StatusCode, ExtractMessage(body, res.StatusCode));
    }

    private static string ExtractMessage(string body, HttpStatusCode status)
    {
        if (string.IsNullOrWhiteSpace(body))
            return $"Backend returned {(int)status}.";

        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.ValueKind == JsonValueKind.Object &&
                doc.RootElement.TryGetProperty("errors", out var errors) &&
                errors.ValueKind == JsonValueKind.Array)
            {
                return string.Join(" ", errors.EnumerateArray().Select(e => e.GetString()));
            }
        }
        catch (JsonException)
        {
            // Not JSON, fall through to the raw text.
        }

        return body.Length > 300 ? body[..300] : body;
    }
}
