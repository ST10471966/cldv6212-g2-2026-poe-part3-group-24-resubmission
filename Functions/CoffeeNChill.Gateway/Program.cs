using Microsoft.OpenApi;
using System.Reflection;

namespace CoffeeNChill.Gateway
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            /using System.Reflection;
            using Microsoft.OpenApi;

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

            // Deliberately NOT inside an IsDevelopment() check: the live VPS demo needs Swagger too
            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "CoffeeNChill API v1");
            });

            app.MapControllers();
            app.Run();/ Add services to the container.

            builder.Services.AddControllers();

            var app = builder.Build();

            // Configure the HTTP request pipeline.

            app.UseAuthorization();


            app.MapControllers();

            app.Run();
        }
    }
}
