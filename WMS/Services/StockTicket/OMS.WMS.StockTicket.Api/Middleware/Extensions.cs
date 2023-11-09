using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Helpers;
using BuildingBlocks.Infrastructure.MappingManager;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using HealthChecks.UI.Client;
using IdentityModel;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;
using Microsoft.OpenApi.Models;
using OMS.WMS.Services.StockTicketService;
using OMS.WMS.StockTicket.Api.Authorization;
using OMS.WMS.StockTicket.Api.Configuration;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Globalization;

namespace OMS.WMS.StockTicket.Api.Middleware;

public static class Extensions
{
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

    public static void ConfigureServices(this IServiceCollection services, IConfiguration Configuration)
    {
        var adminApiConfiguration = Configuration.GetSection(nameof(AdminApiConfiguration)).Get<AdminApiConfiguration>();
        services.AddSingleton(adminApiConfiguration);

        var myAllowedOrigins = "_myAllowedOrigins";

        services.RegisterDatabaseService(Configuration);
        services.AddMapster(maxDepth: 2, withPreserve: false);
        services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));
        services.AddScoped<IWorkflowService, WorkflowService>();
        services.AddScoped<IStockTicketService, StockTicketService>();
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
                                {"ithuba.oms.api.stock-ticket", "" }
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
        services.AddControllers();

        services.AddEndpointsApiExplorer();
    }
}