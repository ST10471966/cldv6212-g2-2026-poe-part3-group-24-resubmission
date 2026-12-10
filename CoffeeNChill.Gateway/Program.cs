using System.Reflection;
using System.Text;
using Azure.Data.Tables;
using Azure.Storage.Blobs;
using CoffeeNChill.Gateway.Swagger;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

string Require(string key) =>
    config[key] ?? throw new InvalidOperationException($"Missing configuration value '{key}'.");

// ---- Azure Storage (Users table, Orders table, staff-docs container) ----
var storageConnection = Require("AzureStorageConnectionString");
builder.Services.AddSingleton(_ => new TableServiceClient(storageConnection));
builder.Services.AddSingleton(_ => new BlobServiceClient(storageConnection));

// ---- Application services ----
builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<UserService>();
builder.Services.AddSingleton<OrderStatusService>();
builder.Services.AddSingleton<DocumentStorageService>();
builder.Services.AddHttpClient<FunctionsApiClient>(client =>
{
    client.BaseAddress = new Uri(Require("Functions:BaseUrl").TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(30);
});

// ---- JWT authentication ----
var jwtKey = Require("Jwt:Key");
if (Encoding.UTF8.GetByteCount(jwtKey) < 32)
    throw new InvalidOperationException("Jwt:Key must be at least 32 characters (256 bits) for HS256.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = Require("Jwt:Issuer"),
            ValidAudience = Require("Jwt:Audience"),
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };

        // Return our standard JSON error instead of an empty 401/403.
        options.Events = new JwtBearerEvents
        {
            OnChallenge = ctx =>
            {
                ctx.HandleResponse();
                return ErrorWriter.WriteAsync(ctx.HttpContext, StatusCodes.Status401Unauthorized,
                    "Authentication required. Provide a valid Bearer token.");
            },
            OnForbidden = ctx => ErrorWriter.WriteAsync(ctx.HttpContext, StatusCodes.Status403Forbidden,
                "Your role is not permitted to perform this action.")
        };
    });
builder.Services.AddAuthorization();

// ---- Controllers: model-validation failures use the same error shape ----
builder.Services.AddControllers().ConfigureApiBehaviorOptions(options =>
{
    options.InvalidModelStateResponseFactory = ctx =>
    {
        var errors = ctx.ModelState
            .Where(e => e.Value?.Errors.Count > 0)
            .SelectMany(e => e.Value!.Errors.Select(x =>
                string.IsNullOrEmpty(x.ErrorMessage) ? $"{e.Key} is invalid." : x.ErrorMessage))
            .ToArray();

        return new BadRequestObjectResult(
            new ErrorResponseDto(400, "Validation failed.", errors, null, ctx.HttpContext.TraceIdentifier));
    };
});

// ---- Swagger / OpenAPI with XML docs and JWT ----
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CoffeeNChill API",
        Version = "v1",
        Description = "Unified gateway for the CoffeeNChill canteen: menu, orders and staff documents. " +
                      "Log in via /api/auth/login, then click Authorize and paste the token."
    });

    var xmlPath = Path.Combine(AppContext.BaseDirectory, $"{Assembly.GetExecutingAssembly().GetName().Name}.xml");
    if (File.Exists(xmlPath))
        c.IncludeXmlComments(xmlPath, includeControllerXmlComments: true);

    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste the JWT only. Swagger adds the 'Bearer ' prefix."
    });
    c.OperationFilter<SecurityRequirementsOperationFilter>();
});

var app = builder.Build();

// Must be first so it catches everything below it.
app.UseMiddleware<ExceptionHandlingMiddleware>();

// Swagger stays on in every environment: the live VPS must serve /swagger.
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "CoffeeNChill API v1");
    c.DocumentTitle = "CoffeeNChill API";
});

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription();
app.MapGet("/health", () => Results.Ok(new { status = "healthy" })).ExcludeFromDescription();

app.Run();
