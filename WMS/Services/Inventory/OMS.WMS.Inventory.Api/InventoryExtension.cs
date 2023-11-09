using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.AttributesManager;
using BuildingBlocks.Infrastructure.Helpers;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.Token;
using BuildingBlocks.Infrastructure.Validation;
using Microsoft.AspNetCore.Localization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OMS.WMS.Inventory.Api.Filters;
using OMS.WMS.Inventory.Api.Mapping;
using OMS.WMS.Inventory.Api.Request;
using OMS.WMS.Inventory.Api.Validators;
using OMS.WMS.Inventory.Service.Contract;
using OMS.WMS.Inventory.Service.Service;
using OMS.WMS.Uom.Api.Request;
using OMS.WMS.Uom.Api.Validators;
using System.Globalization;
using System.Reflection;
using System.Text.Json.Serialization;
using OMS.WMS.Inventory.Api.Configuration;
using OMS.WMS.Inventory.Api.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using IdentityModel;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;

namespace OMS.WMS.Inventory.Api
{
    public static class InventoryExtension
    {
        public static void AddValidationExceptionHandler(this IServiceCollection services)
        {
            services.AddScoped<IValidationExceptionHandler, ValidationExceptionHandler>();
        }

        public static void ConfigureServices(this IServiceCollection services, IConfiguration Configuration)
        {
            var adminApiConfiguration = Configuration.GetSection(nameof(AdminApiConfiguration)).Get<AdminApiConfiguration>();
            services.AddSingleton(adminApiConfiguration);

            services.Configure<IdentityConfig>(Configuration.GetSection("IdentityConfig"));
            services.AddHttpContextAccessor();
            //services.AddTransient<HttpContextHelper>();
            services.AddHttpClient();            

            services.AddScoped<IAddonsService, AddonsService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IUomService, UomService>();

            services.AddTransient<IGetQuery, BaseQuery>();
            services.AddMediatR(c => c.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(IAddonsService))!));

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

            services.RegisterMapsterConfiguration();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();

            services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
            services.AddScoped<ITokenManager, TokenManager>();

            services.RegisterDatabaseService(Configuration);
            services.AddTransient(typeof(IRepositoryService<>), typeof(RepositoryService<>));

            services.AddCors(options =>
            {
                options.AddPolicy("AllowAllOriginsPolicy", policy =>
                {
                    policy.AllowAnyOrigin()
                           .AllowAnyMethod()
                           .AllowAnyHeader();
                });
            });

            services.AddResponseCaching();           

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
                                {"ithuba.oms.api.inventory", "" }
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

            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });

            services.AddRouting(opt => opt.LowercaseUrls = true);
            services.AddHealthChecks();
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
}
