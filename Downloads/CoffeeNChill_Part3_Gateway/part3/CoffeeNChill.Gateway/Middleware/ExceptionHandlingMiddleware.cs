using Azure;

namespace CoffeeNChill.Gateway.Middleware;

/// <summary>
/// Global exception handler. Every unhandled exception becomes a consistent JSON
/// <see cref="ErrorResponseDto"/> and is logged; stack traces never reach clients in production.
/// </summary>
public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger,
    IHostEnvironment env)
{
    public async Task InvokeAsync(HttpContext ctx)
    {
        try
        {
            await next(ctx);
        }
        catch (OperationCanceledException) when (ctx.RequestAborted.IsCancellationRequested)
        {
            // Client disconnected, nothing to send.
        }
        catch (Exception ex)
        {
            if (ctx.Response.HasStarted)
            {
                logger.LogError(ex, "Exception after response started on {Path}", ctx.Request.Path);
                throw;
            }

            var (status, message, errors) = Map(ex);

            if (status >= 500)
                logger.LogError(ex, "Unhandled exception on {Method} {Path}", ctx.Request.Method, ctx.Request.Path);
            else
                logger.LogWarning("{Type} on {Method} {Path}: {Message}",
                    ex.GetType().Name, ctx.Request.Method, ctx.Request.Path, ex.Message);

            await ErrorWriter.WriteAsync(ctx, status, message, errors, env.IsDevelopment() ? ex.Message : null);
        }
    }

    private static (int Status, string Message, string[]? Errors) Map(Exception ex)
    {
        switch (ex)
        {
            case AppValidationException v:
                return (400, v.Message, v.Errors);
            case NotFoundException:
                return (404, ex.Message, null);
            case ConflictException:
                return (409, ex.Message, null);
            case ForbiddenException:
                return (403, ex.Message, null);
            case UnauthorizedAccessException:
                return (401, ex.Message, null);
            case UpstreamException u:
                return u.StatusCode switch
                {
                    400 => (400, u.Message, null),
                    404 => (404, u.Message, null),
                    409 => (409, u.Message, null),
                    _ => (502, "The backend service returned an error.", null)
                };
            case HttpRequestException:
            case TaskCanceledException:
                return (502, "The backend service is unavailable.", null);
            case RequestFailedException:
                return (502, "Azure Storage returned an error.", null);
            case BadHttpRequestException b:
                return (b.StatusCode, "The request could not be processed.", null);
            default:
                return (500, "An unexpected error occurred.", null);
        }
    }
}
