namespace CoffeeNChill.Gateway.Middleware;

public class NotFoundException(string message) : Exception(message);

public class ConflictException(string message) : Exception(message);

public class ForbiddenException(string message) : Exception(message);

public class AppValidationException(params string[] errors) : Exception("Validation failed.")
{
    public string[] Errors { get; } = errors;
}

/// <summary>The Functions app answered with a non-success status.</summary>
public class UpstreamException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;
}
