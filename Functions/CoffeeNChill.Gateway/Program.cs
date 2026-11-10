using CoffeeNChill.Gateway.Middleware;
using Microsoft.OpenApi;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "CoffeeNChill API Gateway",
        Version = "v1",
        Description = "Secure unified gateway for the CoffeeNChill canteen: menu, orders and staff documents."
    });

    // Pulls the /// comments from the controllers into Swagger
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));
});

var app = builder.Build();

app.UseMiddleware<GlobalExceptionMiddleware>();

// Deliberately NOT inside an IsDevelopment() check: the live VPS demo needs Swagger too
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "CoffeeNChill API v1");
});

app.MapControllers();
app.Run();