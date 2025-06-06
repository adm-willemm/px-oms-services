using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using HealthChecks.UI.Client;
using FluentValidation;
using FluentValidation.AspNetCore;

namespace OMS.WMS.Inventory.Api;

using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.MappingManager;

using Inventory.Service.Contract;
using Inventory.Service.Service;
using System.Reflection;
using OMS.WMS.Inventory.Service.Infrastructure.Handlers.InventoryHandlers;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.Validation;
using OMS.WMS.Inventory.Api.Mapping;
using OMS.WMS.Inventory.Api.Validators;
using Microsoft.IdentityModel.Tokens;
using BuildingBlocks.Infrastructure.AttributesManager;
using OMS.WMS.Inventory.Api.Filters;
using OMS.WMS.Inventory.Api.Request;
using OMS.WMS.Uom.Api.Request;
using OMS.WMS.Uom.Api.Validators;
using BuildingBlocks.Infrastructure.Token;
using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Infrastructure.Helpers;
using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;
using Microsoft.IdentityModel.Logging;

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
        IdentityModelEventSource.ShowPII = true;
        services.Configure<IdentityConfig>(config);
        services.AddHttpContextAccessor();
        //services.AddTransient<HttpContextHelper>();
        services.AddHttpClient();
        services.AddSingleton(_config);

        services.AddLogging();
        services.AddScoped<IAddonsService, AddonsService>();
        services.AddScoped<IProductService, ProductService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IUomService, UomService>();        
        services.AddSingleton<ApiKeyAuthorizationFilter>();
        services.AddSingleton<IApiKeyValidator, ApiKeyValidator>();

        services.AddTransient<IGetQuery, BaseQuery>();
        services.AddMediatR(c => c.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(IAddonsService))!));
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<PlaceProductOrderCommand>());

        services.AddScoped<ValidationFilter>();
        services.AddScoped<AuthenticationFilter>();
        services.AddScoped<ValidateProductExistsFilter>();
        services.AddScoped<ValidateInventoryExistsFilter>();
        services.AddScoped<ValidateUomExistsFilter>();

        services.AddValidationService<CreateProductRequest, CreateProductValidator>();
        services.AddValidationService<UpdateProductRequest, UpdateProductValidator>();
        services.AddValidationService<DeleteProductRequest, DeleteProductValidator>();
        services.AddValidationService<ProductStatusRequest, UpdateProductStatusValidator>();
        services.AddValidationService<CreateInventoryRequest, CreateInventoryValidator>();
        services.AddValidationService<UpdateInventoryRequest, UpdateInventoryValidator>();
        services.AddValidationService<DeleteInventoryRequest, DeleteInventoryValidator>();
        services.AddValidationService<CreateUomRequest, CreateUomValidator>();
        services.AddValidationService<UpdateUomRequest, UpdateUomValidator>();

        services.AddSingleton<IReportManager, ReportManager>();

        services.AddValidationServiceFactory();
        services.AddValidationExceptionHandler();        

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        services.AddEndpointsApiExplorer();

        services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
        services.AddScoped<ITokenManager, TokenManager>();

        services.RegisterDatabaseService(_config);
        services.AddTransient(typeof(IRepositoryService<>), typeof(RepositoryService<>));

        services.AddDefaultCorsPolicy();

        services.AddResponseCaching();

        services.AddDefaultSwaggerGen("Ithuba Inventory Services", "Ithuba API Services");       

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

        services.RegisterMapsterConfiguration();
        services.AddRouting(opt => opt.LowercaseUrls = true);
        services.AddHealthChecks();
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        HttpContextHelper.Configure(app.ApplicationServices.GetRequiredService<IHttpContextAccessor>());

        

        // Configure the HTTP request pipeline.
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }

        // Configure the HTTP request pipeline.
        app.UseDefaultSwaggerService("Ithuba Inventory Services API");       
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

        //app.UseMiddleware<AuthorizationMiddleware>();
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
        
    }
}
