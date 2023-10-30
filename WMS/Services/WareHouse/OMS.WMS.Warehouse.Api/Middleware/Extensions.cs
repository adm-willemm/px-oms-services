using Microsoft.OpenApi.Models;
using System.Reflection;

namespace OMS.WMS.Warehouse.Api.Middleware;

public static class Extensions
{
    public static IServiceCollection AddSwaggerService(this IServiceCollection services)
    {
        _ = services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Ithuba Warehouse Services",
                Version = "1.0",
                Description = "Ithuba API Services"
            });
            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Description = "JWT Authorization header using the Bearer scheme.",
                Name = "Authorization",
                In = ParameterLocation.Header,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                Type = SecuritySchemeType.ApiKey
            });
            c.CustomSchemaIds(x => x.FullName);
            c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
            c.EnableAnnotations();
        });
        return services;
    }

    public static IApplicationBuilder UseSwaggerService(this IApplicationBuilder app)
    {
        app.UseSwagger(c => c.SerializeAsV2 = true);
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("../swagger/v1/swagger.json", "Ithuba Warehouse Services API");
        });
        return app;
    }
}