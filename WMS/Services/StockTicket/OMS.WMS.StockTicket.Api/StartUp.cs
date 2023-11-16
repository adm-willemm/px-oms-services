using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using HealthChecks.UI.Client;

namespace OMS.WMS.StockTicket.Api;

using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.MappingManager;

using System.Reflection;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.Validation;
using Microsoft.IdentityModel.Tokens;
using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.Token;
using Microsoft.OpenApi.Models;
using BuildingBlocks.Infrastructure.Helpers;
using OMS.WMS.Services.StockTicketService;
using System.Text.Json;
using OMS.WMS.StockTicket.Api.Middleware;
using Swashbuckle.AspNetCore.SwaggerUI;

public class StartUp
{
    protected readonly IConfiguration _config;
    public StartUp(IConfiguration configuration)
    {
        Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();
        _config = configuration;
    }
    public void ConfigureServices(IServiceCollection services)
    {
        var config = _config.GetSection("IdentityConfig");
        IdentityConfig readconfig = config.Get<IdentityConfig>();

        services.Configure<IdentityConfig>(config);
        services.RegisterDatabaseService(_config);
        services.AddMapster(maxDepth: 2, withPreserve: false);
        services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));
        services.AddScoped<IWorkflowService, WorkflowService>();
        services.AddScoped<IStockTicketService, StockTicketService>();
        services.AddHttpContextAccessor();
        services.AddResponseCaching();
        services.AddDefaultCorsPolicy();
        services.AddAuthorization();
        services.AddRouting(opt => opt.LowercaseUrls = true);
        services.AddHealthChecks();
        services.AddControllers();

        services.AddEndpointsApiExplorer();

        var options = new JsonSerializerOptions
        {
            IgnoreNullValues = true,
            ReferenceHandler = ReferenceHandler.Preserve
        };

        services.AddDefaultSwaggerGen("Ithuba Stock Ticket Services", "Ithuba API Services");
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        HttpContextHelper.Configure(app.ApplicationServices.GetRequiredService<IHttpContextAccessor>());
        
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseDefaultSwaggerService("Ithuba Stock Ticket Services API");
        app.ConfigureExceptionHandler();
        var supportedCultures = new[] { new CultureInfo("en-GB"), new CultureInfo("en-US") };
        app.UseRequestLocalization(new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture("en-GB"),
            SupportedCultures = supportedCultures,
            SupportedUICultures = supportedCultures,
        });

        app.UseRouting();
        app.UseCors(GlobalConstants.DefaultCorsPolicyName);
        app.UseHttpsRedirection();
        app.UseResponseCaching();
        app.UseSwaggerUI(c =>
        {
            c.DefaultModelRendering(ModelRendering.Model);
            c.DefaultModelExpandDepth(1);
        });
        app.UseAuthorization();

        app.UseEndpoints(endpoints =>
        {
            endpoints.MapHealthChecks("/health", new HealthCheckOptions
            {
                AllowCachingResponses = false,
                Predicate = _ => true,
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
            });
            endpoints.MapControllers();
        });
    }
}
