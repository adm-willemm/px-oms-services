using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using HealthChecks.UI.Client;
using Microsoft.IdentityModel.Tokens;
using System.Reflection;

namespace OMS.WMS.CaseManagement.Api;

using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.MappingManager;

using Service.Contract;
using Service.Service;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.Validation;
using OMS.WMS.CaseManagement.Api.Validators;
using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.Token;
using BuildingBlocks.Infrastructure.Helpers;
using OMS.WMS.CaseManagement.Api.Request;
using BuildingBlocks.Infrastructure.AttributesManager;
using OMS.WMS.CaseManagement.Api.Filters;
using OMS.WMS.CaseManagement.Api.Mapping;
using OMS.WMS.Email.Service.Core.Interfaces;
using OMS.WMS.Email.Service.Core.Implementation;
using Rotativa.AspNetCore;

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

        var appconfig = _config.GetSection("AppSettings");
        AppSettings readappconfig = appconfig.Get<AppSettings>();

        services.Configure<AppSettings>(appconfig);


        services.AddControllersWithViews();
        services.AddHttpContextAccessor();
        services.AddHttpClient();
        services.AddTransient<IGetQuery, BaseQuery>();
        services.AddMediatR(c => c.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(ICRMCaseService))!));

        services.AddScoped<ValidationFilter>();
        services.AddScoped<ValidateCaseExistsFilter>();
        services.AddScoped<ValidateCaseNoteExistsFilter>();
        services.AddScoped<ValidateJobCardExistsFilter>();

        services.AddValidationService<CreateCaseRequest, CreateCaseValidator>();
        services.AddValidationService<UpdateCaseRequest, UpdateCaseValidator>();
        services.AddValidationService<AssignCaseToTeamRequest, AssignCaseToTeamValidator>();
        services.AddValidationService<AssignCaseToUserRequest, AssignCaseToUserValidator>();
        services.AddValidationService<AddCaseNoteRequest, AddCaseNoteValidator>();
        services.AddValidationService<UpdateCaseNoteRequest, UpdateCaseNoteValidator>();
        services.AddValidationService<DeleteCaseNoteRequest, DeleteCaseNoteValidator>();
        services.AddValidationService<DeleteCaseRequest, DeleteCaseValidator>();
        services.AddValidationService<UpdateJobCardRequest, UpdateJobCardValidator>();

        services.AddValidationServiceFactory();
        services.AddValidationExceptionHandler();
        services.RegisterMapsterConfiguration();

        services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
        services.AddScoped<ICRMCaseService, CRMCaseService>();
        services.AddScoped<ICrmCaseNoteService, CrmCaseNoteService>();
        services.AddScoped<ICrmAddonsService, CrmAddonsService>();
        services.AddScoped<ICrmTeamService, CrmTeamService>();
        services.AddScoped<IReportManager, ReportManager>();
        services.AddScoped<IJobCardService, JobCardService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IDailyStartEndTimeService, DailyStartEndTimeService>(); 
        services.AddScoped<IJobCardActivityService, JobCardActivityService>();
        services.AddScoped<IJobCardSectionService, JobCardSectionsServices>();
        services.AddScoped<IJobCardActivityStatusService, JobCardActivityStatusServices>();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();

        services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
        services.AddTransient<ITokenManager, TokenManager>();

        services.RegisterDatabaseService(_config);
        services.AddTransient(typeof(IRepositoryService<>), typeof(RepositoryService<>));

        services.AddDefaultCorsPolicy();

        services.AddFluentEmail(_config);

        services.AddResponseCaching();

        services.AddDefaultSwaggerGen("Ithuba Case Management Services", "Ithuba API Services");


        services.AddAuthentication("Bearer")
            .AddJwtBearer("Bearer", options =>
            {
                options.Authority = readconfig.Issuer;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = false,
                };
            })
            .AddOpenIdConnect(options =>
            {
                options.Authority = readconfig.Issuer;
                options.ClientId = readconfig.ClientId;
                options.ClientSecret = readconfig.ClientSecret;
                options.ResponseType = readconfig.ResponseType;
                options.Scope.Add(readconfig.ApiScope);
                options.Scope.Add("openid");
                options.Scope.Add("email");
                options.Scope.Add("profile");
                options.Scope.Add("roles");
                options.SaveTokens = readconfig.SaveTokens;
            });


        services.AddAuthorization();


        services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        });

        

        services.AddRouting(opt => opt.LowercaseUrls = true);
        services.AddHealthChecks();     
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        HttpContextHelper.Configure(app.ApplicationServices.GetRequiredService<IHttpContextAccessor>());
        RotativaConfiguration.Setup(env.WebRootPath, "Rotativa");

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

        app.UseCors(GlobalConstants.DefaultCorsPolicyName);
        app.UseRouting();

        app.UseHttpsRedirection();
        app.UseResponseCaching();

        app.UseAuthentication();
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

        //app.UseRotativa();
    }
}
