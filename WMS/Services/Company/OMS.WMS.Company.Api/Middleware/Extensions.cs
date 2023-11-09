using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.MappingManager;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;
using OMS.WMS.Company.Service.Core.Implementation;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Handler.Retailers;
using System.Text.Json.Serialization;
using OMS.WMS.Company.Api.Configuration;
using OMS.WMS.Company.Api.Authorization;
using IdentityModel;
using BuildingBlocks.Infrastructure.Helpers;
using BuildingBlocks.Infrastructure.Middleware;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;
using System.Globalization;

namespace OMS.WMS.Company.Api.Middleware;

public static class Extensions
{

    public static void ConfigureServices(this IServiceCollection services, IConfiguration Configuration)
    {
        var adminApiConfiguration = Configuration.GetSection(nameof(AdminApiConfiguration)).Get<AdminApiConfiguration>();
        services.AddSingleton(adminApiConfiguration);

        var myAllowedOrigins = "_myAllowedOrigins";

        services.AddHttpContextAccessor();
        services.AddResponseCaching();
        services.AddCors(options =>
        {
            options.AddPolicy(name: myAllowedOrigins,
            builder =>
            {
                builder
                    .SetIsOriginAllowed(origin =>
                    {
                        try
                        {
                            //  todo: implement cors policy
                            return true;
                        }
                        catch (Exception ex)
                        {
                            return false;
                        }
                    })
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .WithMethods("GET", "POST", "OPTIONS");
            });
        });
        services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetRetailerByIdHandler>());
        services.RegisterDatabaseService(Configuration);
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
        services.AddSwaggerGen(); services.AddSwaggerGen(options =>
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
                                {"ithuba.oms.api.company", "" }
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
        app.ConfigureExceptionHandler();
        var supportedCultures = new[] { new CultureInfo("en-GB"), new CultureInfo("en-US") };
        app.UseRequestLocalization(new RequestLocalizationOptions
        {
            DefaultRequestCulture = new RequestCulture("en-GB"),
            SupportedCultures = supportedCultures,
            SupportedUICultures = supportedCultures,
        });
        app.UseHttpsRedirection();
        app.UseResponseCaching();
        app.UseAuthorization();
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