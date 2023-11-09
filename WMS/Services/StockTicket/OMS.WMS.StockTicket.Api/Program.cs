using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.MappingManager;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
 
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;
using OMS.WMS.Services.StockTicketService;
using OMS.WMS.StockTicket.Api.Configuration;
using OMS.WMS.StockTicket.Api.Middleware;
using Serilog;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

public class Program
{
    public static void Main(string[] args)
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateBootstrapLogger();

        Log.Information("Starting up");
        
        try
        {
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                ApplicationName = typeof(Program).Assembly.FullName,
                ContentRootPath = Directory.GetCurrentDirectory(),
            });            
            var options = new JsonSerializerOptions
            {
                IgnoreNullValues = true,
                ReferenceHandler = ReferenceHandler.Preserve
            };

            builder.Services.ConfigureServices(builder.Configuration);

            var app = builder.Build();
            var adminApiConfiguration = builder.Configuration.GetSection(nameof(AdminApiConfiguration)).Get<AdminApiConfiguration>();

            app.ConfigureAppBuilder(builder.Environment, adminApiConfiguration);

            if (app.Environment.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }                                       
            app.Run();
        }
        catch (Exception ex)
        {
            string type = ex.GetType().Name;
            if (type.Equals("StopTheHostException", StringComparison.Ordinal))
            {
                throw;
            }

            Log.Fatal(ex, "Unhandled exception");
        }
        finally
        {
            Log.Information("Shut down complete");
            Log.CloseAndFlush();
        }
    }
}
