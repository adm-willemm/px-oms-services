using Microsoft.OpenApi.Models;

namespace OMS.WMS.StockTicket.Api.Middleware;

public static class Extensions
{
    public static IServiceCollection AddSwaggerService(this IServiceCollection services)
    {
        _ = services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "Ithuba StockTicket Services",
                Version = "1.0",
                Description = "StockTicket API Services"
            });
            c.CustomSchemaIds(x => x.FullName);
            c.SchemaFilter<DocumentFilter>();
            c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
        });
        return services;
    }

    public static IApplicationBuilder UseSwaggerService(this IApplicationBuilder app)
    {
        app.UseSwagger(c => c.SerializeAsV2 = true);
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("./v1/swagger.json", "Ithuba StockTicket Services API");
        });
        return app;
    }
}