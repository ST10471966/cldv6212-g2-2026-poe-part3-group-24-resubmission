using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace CoffeeNChill.Gateway.Swagger;

/// <summary>
/// Adds the Bearer padlock and 401/403 responses only to protected endpoints,
/// so public and protected routes are visibly different in Swagger UI.
/// </summary>
public class SecurityRequirementsOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata ?? new List<object>();
        var protectedEndpoint = metadata.OfType<IAuthorizeData>().Any() && !metadata.OfType<IAllowAnonymous>().Any();
        if (!protectedEndpoint) return;

        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Missing, invalid or expired token." });
        operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Authenticated, but the role is not permitted." });

        operation.Security = new List<OpenApiSecurityRequirement>
        {
            new()
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                }] = Array.Empty<string>()
            }
        };
    }
}
