using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

using HealthChecks.UI.Client;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace OMS.WMS.Workflow.Api;

using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.MappingManager;
using BuildingBlocks.Domain.Entities;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Core.Implementation;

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
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<Domain.Models.Handlers.ProcessStockTicketWorkflowHandler>());
        services.RegisterDatabaseService(_config);
        services.AddMapster(maxDepth: 2, withPreserve: false);
        Config.MapsterConfig.RegisterMapsterConfiguration(services);
        services.AddScoped(typeof(BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.IRepositoryService<>), typeof(BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services.RepositoryService<>));

        services.AddTransient<Domain.Services.IApprovalService, Domain.Services.ApprovalService>();
        services.AddTransient<Domain.Services.IStockTicketWorkflowService, Domain.Services.StockTicketWorkflowService>();
        services.AddTransient<Domain.Services.ICompanyWorkflowService, Domain.Services.CompanyWorkflowService>();
        services.AddTransient<Domain.Services.IWorkflowsTypeService, Domain.Services.WorkflowsTypeService>();
        services.AddTransient<Domain.Services.IJobCardWorkflowService, Domain.Services.JobCardWorkflowService>();
        services.AddTransient<Domain.Services.ICRMCaseWorkflowService, Domain.Services.CRMCaseWorkflowService>();
        services.AddTransient<ICompanyDeltaService, CompanyDeltaService>();

        

        services.AddTransient<BuildingBlocks.Infrastructure.Report.IReportManager, BuildingBlocks.Infrastructure.Report.ReportManager>();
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
        services.AddDefaultSwaggerGen("Ithuba Workflow Services", "Ithuba Workflow API Services");
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        // Configure the HTTP request pipeline.
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseDefaultSwaggerService("Ithuba Workflow Services API");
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
