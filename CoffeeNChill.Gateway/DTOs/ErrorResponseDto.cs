namespace CoffeeNChill.Gateway.DTOs;

/// <summary>Standard error body returned by every failing endpoint.</summary>
/// <param name="StatusCode">HTTP status code.</param>
/// <param name="Message">Short, safe description of what went wrong.</param>
/// <param name="Errors">Individual validation problems, when applicable.</param>
/// <param name="Detail">Exception detail (Development environment only).</param>
/// <param name="TraceId">Correlates the response with server logs.</param>
public record ErrorResponseDto(int StatusCode, string Message, string[]? Errors, string? Detail, string TraceId);
