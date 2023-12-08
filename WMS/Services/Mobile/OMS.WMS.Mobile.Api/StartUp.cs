
using System.Globalization;
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;
using HealthChecks.UI.Client;

using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.MappingManager;
using BuildingBlocks.Infrastructure.Middleware;
using OMS.WMS.Mobile.Domain.Services;
using Microsoft.EntityFrameworkCore;
using OMS.WMS.Data;
using Microsoft.Extensions.DependencyInjection;

namespace OMS.WMS.Mobile.Api;

public class StartUp
{
    protected readonly IConfiguration _config;

    public StartUp(IConfiguration configuration)
    {
        _config = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddHttpContextAccessor();
        services.AddResponseCaching();
        services.AddDefaultCorsPolicy();
        services.AddMediatR(cnfg => cnfg.RegisterServicesFromAssembly(typeof(StartUp).Assembly));
        services.AddMediatR(cnfg => cnfg.RegisterServicesFromAssembly(typeof(Domain.Models.InitDeviceLinkCommand).Assembly));
        
        services.RegisterDatabaseService(_config);
        //var connectionString = _config.GetConnectionString("oms-wms-conn");

        //if (string.IsNullOrEmpty(connectionString)) throw new ArgumentNullException();
        //services.AddDbContext<Domain.MobileDbContext>(options => options.UseSqlServer(connectionString).EnableDetailedErrors());


        services.AddMapster(maxDepth: 2, withPreserve: false);

        services.AddScoped(typeof(BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.IRepositoryService<>), typeof(BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.RepositoryService<>));
        services.AddScoped<IDataService, DataService>();

        //services.AddTransient<IRetailerService, RetailerService>();
        //services.AddTransient<ICompanyService, CompanyService>();
        //services.AddTransient<IContactService, ContactService>();
        //services.AddTransient<IRetailerUtilityService, RetailerUtilityService>();
        //services.AddTransient<ICompanyUtilityService, CompanyUtilityService>();
        //services.AddTransient<IRetailerNoteService, RetailerNoteService>();
        //services.AddTransient<ISupplierService, SupplierService>();
        //services.AddTransient<IRegionService, RegionService>();
        //services.AddTransient<IProvinceService, ProvinceService>();
        //services.AddTransient<IReportManager, ReportManager>();
        services.AddAuthorization();

        //services.AddFluentValidationAutoValidation();
        //services.AddFluentValidationClientsideAdapters();
        //services.AddValidatorsFromAssembly(typeof(Program).Assembly);
        services.AddRouting(opt => opt.LowercaseUrls = true);
        services.AddHealthChecks();
        services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });


        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();
        services.AddDefaultSwaggerGen("iThuba Mobile Services", "Mobile API Services");
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseDefaultSwaggerService("iThuba Mobile Services API");
        //app.ConfigureExceptionHandler();
        var supportedCultures = new[] { new CultureInfo("en-GB"), new CultureInfo("en-US") };
        app.UseRequestLocalization(new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture("en-GB"),
            SupportedCultures = supportedCultures,
            SupportedUICultures = supportedCultures,
        });

        app.UseRouting();
        //app.UseHttpsRedirection();
        app.UseResponseCaching();
        app.UseAuthorization();
        app.UseCors(BuildingBlocks.Domain.Constants.GlobalConstants.DefaultCorsPolicyName);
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
