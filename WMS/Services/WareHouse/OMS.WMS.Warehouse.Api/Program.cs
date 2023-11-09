using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.MappingManager;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;
using Newtonsoft.Json;
using OMS.WMS.Warehouse.Api.Configuration;
using OMS.WMS.Warehouse.Api.Middleware;
using OMS.WMS.WareHouse.Service.Core.Implementation;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Handlers.Courier;

using Serilog;
using System.Globalization;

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
    
    JsonSerializerSettings settings = new()
    {
        NullValueHandling = NullValueHandling.Ignore,
        ReferenceLoopHandling = ReferenceLoopHandling.Ignore
    };
    JsonConvert.DefaultSettings = () => settings;

    // Add services to the container.
    builder.Services.ConfigureServices(builder.Configuration);   
    var app = builder.Build();  
    var adminApiConfiguration = builder.Configuration.GetSection(nameof(AdminApiConfiguration)).Get<AdminApiConfiguration>();
    app.ConfigureAppBuilder(builder.Environment, adminApiConfiguration);
    app.ConfigureExceptionHandler();    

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
