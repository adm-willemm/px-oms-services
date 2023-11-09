using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

using System.Text.Json.Serialization;

namespace BuildingBlocks.Infrastructure.Extensions;

using MappingManager;
using Microsoft.OpenApi.Models;

/// <summary>
/// global startup-class extension builder
/// </summary>
public static class StartUpExtensions
{
    public static void UseCors(this WebApplication app)
    {
        app.UseCors(Domain.Constants.GlobalConstants.DefaultCorsPolicyName);
    }
    public static IServiceCollection AddBaseServices(this IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddResponseCaching();
        services.AddDefaultCorsPolicy();
        services.AddMapster();
        services.AddAuthorization();

        services.AddRouting(opt => opt.LowercaseUrls = true);
        services.AddHealthChecks();
        services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });

        return services;
    }
    public static IServiceCollection AddDefaultSwaggerGen(this IServiceCollection services, string title, string desc, string ver = "")
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = title,
                Description = desc,
                Version = string.IsNullOrEmpty(ver) ? "1.0" : ver
            });
            c.CustomSchemaIds(x => x.FullName);
            c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
        });

        return services;
    }
    public static IApplicationBuilder UseDefaultSwaggerService(this IApplicationBuilder app, string name)
    {
        app.UseSwagger(c => c.SerializeAsV2 = true);
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("./v1/swagger.json", name);
        });
        return app;
    }
    public static IServiceCollection AddDefaultCorsPolicy(this IServiceCollection services)
    {
        /// todo:   complete implementation, default to open policy!
        return services.AddCors(options =>
                            options.AddPolicy(
                                        name: Domain.Constants.GlobalConstants.DefaultCorsPolicyName,
                                        builder => builder
                                                    //.WithOrigins()
                                                    .AllowAnyOrigin()
                                                    .AllowAnyMethod()
                                                    .AllowAnyHeader()
                                                    .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                                                    .SetIsOriginAllowed(origin =>
                                                    {
                                                        try
                                                        {
                                                            //  todo: implement cors policy
                                                            return true;
                                                        }
                                                        catch (Exception ex)
                                                        {
                                                            return false;
                                                        }
                                                    })));
    }
    //public static IServiceCollection UseCors(this IServiceCollection services, AdminConfiguration adminApiConfiguration)
    //{
    //    services.AddCors(options =>
    //    {
    //        options.AddDefaultPolicy(
    //            builder =>
    //            {
    //                if (adminApiConfiguration.CorsAllowAnyOrigin)
    //                {
    //                    builder.AllowAnyOrigin();
    //                }
    //                else
    //                {
    //                    builder.WithOrigins(adminApiConfiguration.CorsAllowOrigins);
    //                }

    //                builder.AllowAnyHeader();
    //                builder.AllowAnyMethod();
    //            });
    //    });

    //    return services;
    //}
}

