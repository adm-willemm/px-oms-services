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

var myAllowedOrigins = "_myAllowedOrigins";
try
{
    var builder = WebApplication.CreateBuilder(new WebApplicationOptions
    {
        ApplicationName = typeof(Program).Assembly.FullName,
        ContentRootPath = Directory.GetCurrentDirectory(),
    });

    // Add services to the container.

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddResponseCaching();
    builder.Services.AddCors(options =>
    {
        options.AddPolicy(name: myAllowedOrigins,
            builder =>
            {
                builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
            });
    });
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreateCourierHandler>());
    builder.Services.RegisterDatabaseService(builder.Configuration);
    builder.Services.AddMapster(maxDepth: 2, withPreserve: false);
    builder.Services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));
    builder.Services.AddTransient<ICourierDriverService, CourierDriverService>();
    builder.Services.AddTransient<ICourierService, CourierService>();
    builder.Services.AddTransient<IDeviceService, DeviceService>();
    builder.Services.AddTransient<IVehicleTypeService, VehicleTypeService>();
    builder.Services.AddTransient<IWarehouseTypeService, WarehouseTypeService>();
    builder.Services.AddTransient<IWarehouseService, WarehouseService>();
    builder.Services.AddTransient<IWarehouseLocationService, WarehouseLocationService>();
    builder.Services.AddTransient<IRegionService, RegionService>();
    builder.Services.AddTransient<ICompanyService, CompanyService>();
    builder.Services.AddTransient<IReportManager, ReportManager>();
    builder.Services.AddTransient<IPersonService, PersonService>();
    builder.Services.AddTransient<IMobileWarehouseService, MobileWarehouseService>();
    builder.Services.AddAuthorization();
    builder.Services.AddFluentValidationAutoValidation();
    builder.Services.AddFluentValidationClientsideAdapters();
    builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
    builder.Services.AddRouting(opt => opt.LowercaseUrls = true);
    builder.Services.AddHealthChecks();
    builder.Services.AddControllers();

    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerService();
    builder.Services.AddMapster(maxDepth: 2, withPreserve: false);

    JsonSerializerSettings settings = new()
    {
        NullValueHandling = NullValueHandling.Ignore,
        ReferenceLoopHandling = ReferenceLoopHandling.Serialize
    };
    JsonConvert.DefaultSettings = () => settings;


    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }
    app.UseSwaggerService();
    app.ConfigureExceptionHandler();
    var supportedCultures = new[] { new CultureInfo("en-GB"), new CultureInfo("en-US") };
    app.UseRequestLocalization(new RequestLocalizationOptions
    {
        DefaultRequestCulture = new RequestCulture("en-GB"),
        SupportedCultures = supportedCultures,
        SupportedUICultures = supportedCultures,
    });

    app.UseRouting();
    app.UseCors(myAllowedOrigins);
    app.UseHttpsRedirection();
    app.UseResponseCaching();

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
