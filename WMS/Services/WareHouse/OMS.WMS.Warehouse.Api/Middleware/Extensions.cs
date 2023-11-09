using Amazon.Runtime.Internal.Transform;
using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Helpers;
using BuildingBlocks.Infrastructure.MappingManager;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using HealthChecks.UI.Client;
using IdentityModel;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.OpenApi.Models;
using OMS.WMS.Warehouse.Api.Authorization;
using OMS.WMS.Warehouse.Api.Configuration;
using OMS.WMS.WareHouse.Service.Core.Implementation;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Handlers.Courier;
using System.Reflection;

namespace OMS.WMS.Warehouse.Api.Middleware;

public static class Extensions
{

    public static void ConfigureServices(this IServiceCollection services, IConfiguration Configuration)
    {
        var myAllowedOrigins = "_myAllowedOrigins";
        var adminApiConfiguration = Configuration.GetSection(nameof(AdminApiConfiguration)).Get<AdminApiConfiguration>();

        services.AddSingleton(adminApiConfiguration);
        services.AddHttpContextAccessor();
        services.AddResponseCaching();
        services.AddCors(options =>
        {
            options.AddPolicy(name: myAllowedOrigins,
                builder =>
                {
                    builder.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
                });
        });
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<CreateCourierHandler>());
        services.RegisterDatabaseService(Configuration);
        services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));
        services.AddTransient<ICourierDriverService, CourierDriverService>();
        services.AddTransient<ICourierService, CourierService>();
        services.AddTransient<IDeviceService, DeviceService>();
        services.AddTransient<IVehicleTypeService, VehicleTypeService>();
        services.AddTransient<IWarehouseTypeService, WarehouseTypeService>();
        services.AddTransient<IWarehouseService, WarehouseService>();
        services.AddTransient<IWarehouseLocationService, WarehouseLocationService>();
        services.AddTransient<IRegionService, RegionService>();
        services.AddTransient<ICompanyService, CompanyService>();
        services.AddTransient<IReportManager, ReportManager>();
        services.AddTransient<IPersonService, PersonService>();
        services.AddTransient<IMobileWarehouseService, MobileWarehouseService>();
        services.AddFluentValidationAutoValidation();
        services.AddFluentValidationClientsideAdapters();
        services.AddValidatorsFromAssembly(typeof(Program).Assembly);
        services.AddRouting(opt => opt.LowercaseUrls = true);
        services.AddHealthChecks();
        services.AddControllers();
        services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc(adminApiConfiguration.ApiVersion, new OpenApiInfo { Title = adminApiConfiguration.ApiName, Version = adminApiConfiguration.ApiVersion });

            options.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.OAuth2,
                Flows = new OpenApiOAuthFlows
                {
                    AuthorizationCode = new OpenApiOAuthFlow
                    {
                        AuthorizationUrl = new Uri($"{adminApiConfiguration.IdentityServerBaseUrl}/connect/authorize"),
                        TokenUrl = new Uri($"{adminApiConfiguration.IdentityServerBaseUrl}/connect/token"),
                        Scopes = new Dictionary<string, string> {
                                {"ithuba.oms.api.warehouse", "" }
                            }
                    }
                }
            });
            options.OperationFilter<AuthorizeCheckOperationFilter>();
        });
        services.AddAuthentication(options =>
        {
            options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultForbidScheme = JwtBearerDefaults.AuthenticationScheme;
        })
                .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
                {
                    options.Authority = adminApiConfiguration.IdentityServerBaseUrl;
                    options.RequireHttpsMetadata = adminApiConfiguration.RequireHttpsMetadata;
                    options.Audience = adminApiConfiguration.OidcApiName;
                });
        services.AddAuthorization(options =>
        {
            options.AddPolicy("RequireAdministratorRole",
                policy =>
                {
                    policy.RequireAssertion(context => context.User.HasClaim(c =>
                            ((c.Type == JwtClaimTypes.Role && c.Value == adminApiConfiguration.AdministrationRole) ||
                            (c.Type == $"client_{JwtClaimTypes.Role}" && c.Value == adminApiConfiguration.AdministrationRole))
                        ) && context.User.HasClaim(c => c.Type == JwtClaimTypes.Scope && c.Value == adminApiConfiguration.OidcApiName)
                    );
                    policy.AddAuthenticationSchemes("Cookie, Bearer");
                });
        });
        services.AddRouting(opt => opt.LowercaseUrls = true);
        services.AddHealthChecks();
        services.AddEndpointsApiExplorer();
        services.AddMapster(maxDepth: 2, withPreserve: false);
    }        

    public static void ConfigureAppBuilder(this IApplicationBuilder app, IWebHostEnvironment env, AdminApiConfiguration adminApiConfiguration)
    {
        app.AddForwardHeaders();
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
        }
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.OAuthClientId(adminApiConfiguration.OidcSwaggerUIClientId);
            c.OAuthAppName(adminApiConfiguration.ApiName);
            c.OAuthUsePkce();
        });
        app.UseRouting();
        app.UseAuthentication();
        app.UseCors();
        app.UseAuthorization();
        app.UseEndpoints(endpoints =>
        {
            endpoints.MapControllers();

            endpoints.MapHealthChecks("/health", new HealthCheckOptions
            {
                ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse
            });
        });
    }
}