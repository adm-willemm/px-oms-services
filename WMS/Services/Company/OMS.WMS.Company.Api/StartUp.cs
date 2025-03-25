using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

using HealthChecks.UI.Client;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace OMS.WMS.Company.Api;

using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.MappingManager;

using Service.Handler.Retailers;
using Service.Core.Implementation;
using Service.Core.Interfaces;
using BuildingBlocks.Domain.Constants;
using Microsoft.AspNetCore.Http.Features;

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
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetRetailerByIdHandler>());
        services.RegisterDatabaseService(_config);
        services.AddMapster(maxDepth: 2, withPreserve: false);
        services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));
        services.AddTransient<IRetailerService, RetailerService>();
        services.AddTransient<ICompanyService, CompanyService>();
        services.AddTransient<IContactService, ContactService>();
        services.AddTransient<IRetailerUtilityService, RetailerUtilityService>();
        services.AddTransient<ICompanyUtilityService, CompanyUtilityService>();
        services.AddTransient<IRetailerNoteService, RetailerNoteService>();
        services.AddTransient<ISupplierService, SupplierService>();
        services.AddTransient<IRegionService, RegionService>();
        services.AddTransient<IProvinceService, ProvinceService>();
        services.AddTransient<ICountryService, CountryService>();
        services.AddTransient<IReportManager, ReportManager>();
        services.AddTransient<ICompanyDeltaService, CompanyDeltaService>();
        services.AddTransient<IBusinessHourService, BusinessHourService>();
        services.AddTransient<IBankBranchService, BankBranchService>();
        services.AddAuthorization();

        services.AddFluentValidationAutoValidation();
        services.AddFluentValidationClientsideAdapters();
        services.AddValidatorsFromAssembly(typeof(Program).Assembly);
        services.AddRouting(opt => opt.LowercaseUrls = true);
        services.AddHealthChecks();
        services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });

        services.Configure<FormOptions>(options => {
            options.MultipartBodyLengthLimit = 104857600;
        }) ;


        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();
        services.AddDefaultSwaggerGen("Ithuba Company Services", "Ithuba API Services");
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        // Configure the HTTP request pipeline.
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseDefaultSwaggerService("Ithuba Company Services API");
        app.ConfigureExceptionHandler();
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
        app.UseCors(GlobalConstants.DefaultCorsPolicyName);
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
