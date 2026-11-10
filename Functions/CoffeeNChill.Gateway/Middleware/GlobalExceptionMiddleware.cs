using CoffeeNChill.Gateway.Exceptions;

namespace CoffeeNChill.Gateway.Middleware;

/// <summary>
/// Catches every unhandled exception and returns a consistent RFC 7807 problem response,
/// so clients never see stack traces.
/// </summary>
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;
    private readonly IHostEnvironment _environment;

    public GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        _next = next;
        _logger = logger;
        _environment = environment;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            // The client disconnected, so there is nobody to respond to
        }
        catch (Exception ex)
        {
            if (context.Response.HasStarted) throw;
            await WriteProblemAsync(context, ex);
        }
    }

    private async Task WriteProblemAsync(HttpContext context, Exception ex)
    {
        var (status, title) = ex switch
        {
            NotFoundException => (StatusCodes.Status404NotFound, "The requested resource was not found."),
            HttpRequestException => (StatusCodes.Status502BadGateway, "A backing service could not be reached or returned an error."),
            TaskCanceledException => (StatusCodes.Status504GatewayTimeout, "A backing service took too long to respond."),
            _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
        };

        if (status >= 500)
            _logger.LogError(ex, "Unhandled exception for {Method} {Path}", context.Request.Method, context.Request.Path);
        else
            _logger.LogWarning("{Message} for {Method} {Path}", ex.Message, context.Request.Method, context.Request.Path);

        // Exception details are only exposed in Development (and for our own NotFoundException)
        var detail = ex is NotFoundException || _environment.IsDevelopment() ? ex.Message : null;

        var problem = Results.Problem(
            statusCode: status,
            title: title,
            detail: detail,
            instance: context.Request.Path.Value,
            extensions: new Dictionary<string, object?> { ["traceId"] = context.TraceIdentifier });

        await problem.ExecuteAsync(context);
    }
}