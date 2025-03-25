
using System.Globalization;
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

using Serilog;
using HealthChecks.UI.Client;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace OMS.WMS.Warehouse.Api;

using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.MappingManager;
using System.Linq;

//using Service.Core.Interfaces;
//using Service.Core.Implementation;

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
        services.AddHttpContextAccessor();
        services.AddResponseCaching();
        services.AddDefaultCorsPolicy();

        var assyNames = new string[] { "OMS.WMS.Warehouse.Api", "OMS.WMS.WareHouse.Service" };
        AppDomain.CurrentDomain.GetAssemblies()
                    .Where(assy => assyNames.Contains(assy.GetName().Name))
                    .ToList().ForEach(assy =>
                    {
                        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assy));
                    });

        services.RegisterDatabaseService(_config);
        services.AddMapster(maxDepth: 2, withPreserve: false);
        services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));
        services.AddTransient<WareHouse.Service.Core.Interfaces.ICourierDriverService, WareHouse.Service.Core.Implementation.CourierDriverService>();
        services.AddTransient<WareHouse.Service.Core.Interfaces.ICourierService, WareHouse.Service.Core.Implementation.CourierService>();
        services.AddTransient<WareHouse.Service.Core.Interfaces.IDeviceService, WareHouse.Service.Core.Implementation.DeviceService>();
        services.AddTransient<WareHouse.Service.Core.Interfaces.IWarehouseTypeService, WareHouse.Service.Core.Implementation.WarehouseTypeService>();
        services.AddTransient<WareHouse.Service.Core.Interfaces.IWarehouseService, WareHouse.Service.Core.Implementation.WarehouseService>();
        services.AddTransient<WareHouse.Service.Core.Interfaces.IWarehouseLocationService, WareHouse.Service.Core.Implementation.WarehouseLocationService>();
        services.AddTransient<WareHouse.Service.Core.Interfaces.IRegionService, WareHouse.Service.Core.Implementation.RegionService>();
        services.AddTransient<WareHouse.Service.Core.Interfaces.ICompanyService, WareHouse.Service.Core.Implementation.CompanyService>();
        services.AddTransient<WareHouse.Service.Core.Interfaces.IPersonService, WareHouse.Service.Core.Implementation.PersonService>();
        services.AddTransient<WareHouse.Service.Core.Interfaces.IStockAuditService, WareHouse.Service.Core.Implementation.StockAuditService>();
        services.AddTransient<IReportManager, ReportManager>();

        services.AddAuthorization();
        services.AddFluentValidationAutoValidation();
        services.AddFluentValidationClientsideAdapters();
        services.AddValidatorsFromAssembly(typeof(Program).Assembly);
        services.AddRouting(opt => opt.LowercaseUrls = true);
        services.AddHealthChecks();
        //services.AddControllers();

        services
            .AddControllers()
            .AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();
        services.AddDefaultSwaggerGen("Ithuba Warehouse Services", "Ithuba API Services");
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        // Configure the HTTP request pipeline.

        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        app.UseDefaultSwaggerService("Ithuba Warehouse Services API");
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
