namespace CoffeeNChill.Gateway.Middleware;

/// <summary>Writes the standard <see cref="ErrorResponseDto"/> body. Shared by the exception middleware and JWT events.</summary>
public static class ErrorWriter
{
    public static Task WriteAsync(HttpContext ctx, int status, string message, string[]? errors = null, string? detail = null)
    {
        ctx.Response.StatusCode = status;
        if (status == StatusCodes.Status401Unauthorized)
            ctx.Response.Headers.WWWAuthenticate = "Bearer";

        return ctx.Response.WriteAsJsonAsync(
            new ErrorResponseDto(status, message, errors, detail, ctx.TraceIdentifier));
    }
}
