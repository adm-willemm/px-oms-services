using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using HealthChecks.UI.Client;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace OMS.WMS.CaseManagement.Api;

using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.MappingManager;

using Service.Contract;
using Service.Service;
using System.Reflection;
using OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;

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
        services.AddHttpContextAccessor();
        services.AddResponseCaching();
        services.AddDefaultCorsPolicy();
        services.AddTransient<IGetQuery, BaseQuery>();
        services.AddMediatR(c => c.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(ICrmCaseService))!));
        services.RegisterDatabaseService(_config);
        services.AddMapster(maxDepth: 2, withPreserve: false);
        services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));
        services.AddTransient<ICrmAddonsService, CrmAddonsService>();
        services.AddTransient<ICrmCaseNoteService, CrmCaseNoteService>();
        services.AddTransient<ICrmCaseService, CrmCaseService>();
        services.AddTransient<ICrmTeamService, CrmTeamService>();
        services.AddTransient<IJobCardService, JobCardService>();
        services.AddTransient<IReportManager, ReportManager>();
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

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();
        services.AddDefaultSwaggerGen("Ithuba Case Management Services", "Ithuba API Services");
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        // Configure the HTTP request pipeline.
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseDefaultSwaggerService("Ithuba Case Management Services API");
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
        app.UseCors();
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
