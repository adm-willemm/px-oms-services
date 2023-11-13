using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using HealthChecks.UI.Client;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace OMS.WMS.UserProfile.Api;

using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.MappingManager;

using Service.Contract;
using Service.Service;
using System.Reflection;
using OMS.WMS.UserProfile.Service.Infrastructure.Handlers.CrmPerson;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.Validation;
using OMS.WMS.UserProfile.Api.Mapping;
using OMS.WMS.UserProfile.Api.Validators;
using Microsoft.IdentityModel.Tokens;
using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.Token;
using OMS.WMS.UserProfile.Api.Request;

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
        services.AddHttpClient();
        services.AddHttpContextAccessor();
        services.AddResponseCaching();
        services.AddDefaultCorsPolicy();
        services.AddTransient<IGetQuery, BaseQuery>();
        services.AddMediatR(c => c.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(IPersonService))!));

        services.AddScoped<ValidationFilter>();

        services.AddValidationService<CreateDeviceUserRequest, CreateDeviceUserValidator>();

        services.AddValidationServiceFactory();
        services.AddValidationExceptionHandler();

        services.RegisterMapsterConfiguration();

        services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));
        services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
        services.AddScoped<IPersonService, PersonService>();
        services.AddScoped<IDeviceUserService, DeviceUserService>();

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();

        services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
        services.AddTransient<ITokenManager, TokenManager>();

        services.RegisterDatabaseService(_config);
        services.AddMapster(maxDepth: 2, withPreserve: false);


        services.AddTransient<IReportManager, ReportManager>();


        services.AddAuthentication("Bearer")
                .AddJwtBearer("Bearer", options =>
                {
                    options.Authority = readconfig.DiscoveryUrl;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                    };
                })
                .AddOpenIdConnect(options =>
                {
                    options.Authority = readconfig.DiscoveryUrl; // Replace with your Identity Server URL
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
        services.AddDefaultSwaggerGen("Ithuba User Profile Services", "Ithuba API Services");
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        // Configure the HTTP request pipeline.
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        app.UseDefaultSwaggerService("Ithuba User Profile Services API");
        app.ConfigureExceptionHandler();
        var supportedCultures = new[] { new CultureInfo("en-GB"), new CultureInfo("en-US") };
        app.UseRequestLocalization(new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture("en-GB"),
            SupportedCultures = supportedCultures,
            SupportedUICultures = supportedCultures,
        });

        app.UseRouting();
        app.UseHttpsRedirection();
        app.UseResponseCaching();
        app.UseAuthentication();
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
