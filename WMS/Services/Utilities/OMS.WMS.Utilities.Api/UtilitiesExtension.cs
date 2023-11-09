using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.Validation;
using HealthChecks.UI.Client;
using IdentityModel;
using IdentityServer4.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OMS.WMS.Utilities.Api.Authorization;
using OMS.WMS.Utilities.Api.Configuration;
using OMS.WMS.Utilities.Api.Middleware;
using OMS.WMS.Utilities.Api.Validators;
using OMS.WMS.Utilities.Service.Config;
using OMS.WMS.Utilities.Service.Service;
using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Text.Json.Serialization;

namespace OMS.WMS.Utilities.Api
{
    public static class UtilitiesExtension
    {
        public static void AddValidationExceptionHandler(this IServiceCollection services)
        {
            services.AddScoped<IValidationExceptionHandler, ValidationExceptionHandler>();
        }

        public static void ConfigureServices(this IServiceCollection services, IConfiguration Configuration)
        {
            var adminApiConfiguration = Configuration.GetSection(nameof(AdminApiConfiguration)).Get<AdminApiConfiguration>();
            services.AddSingleton(adminApiConfiguration);
            services.AddSingleton<ICorsPolicyService>((container) => {
                var logger = container.GetRequiredService<ILogger<DefaultCorsPolicyService>>();
                return new DefaultCorsPolicyService(logger)
                {
                    AllowAll = true
                };
            });
            services.AddHttpContextAccessor();
            services.AddHttpClient();
            services.AddHttpContextAccessor();
            services.AddControllers(options =>
            {
                options.CacheProfiles.Add(
                            CacheConstants.DefaultCachePolicyName, new CacheProfile
                            {
                                Duration = 3600,
                                Location = ResponseCacheLocation.Client,
                                NoStore = false
                            });
            });
            services.RegisterMapsterConfiguration();
            services.AddSingleton<ICreateUpdateQuery, BaseQuery>();
            services.AddSingleton<IGetQuery, BaseQuery>();
            services.AddSingleton<IReportManager, ReportManager>();
            services.RegisterDatabaseService(Configuration);
            services.AddTransient(typeof(IRepositoryService<>), typeof(RepositoryService<>));
            services.AddResponseCaching();           
            services.AddScoped<ValidationFilter>();
            services.AddValidationService<DocumentsUploadRequest, DocumentsUploadValidator>();
            services.AddScoped<IFileProvider, PhysicalFileProvider>();
            services.AddValidationServiceFactory();
            services.AddValidationExceptionHandler();
            services.AddEndpointsApiExplorer();
            services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
            services.AddScoped<IDocumentManagementService, DocumentManagementService>();
            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });
            services.AddControllers();
            services.AddMediatR(c => c.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(IDocumentManagementService))!));
            services.AddCors(options =>
            {
                options.AddPolicy(name: "AllowAllReq",
                                 policy =>
                                 {
                                     policy.AllowAnyOrigin()
                                           .AllowAnyHeader()
                                           .AllowAnyMethod();
                                 });
            });
            services.AddResponseCaching(options =>
                                    {
                                        options.MaximumBodySize = 1024;
                                        options.UseCaseSensitivePaths = true;
                                    });
            services.AddResponseCompression(options =>
            {
                options.EnableForHttps = true;
                options.Providers.Add<BrotliCompressionProvider>();
                options.Providers.Add<GzipCompressionProvider>();
            });
            services.Configure<BrotliCompressionProviderOptions>(options => options.Level = CompressionLevel.Optimal);
            services.Configure<GzipCompressionProviderOptions>(options => options.Level = CompressionLevel.Optimal);
            services.AddMemoryCache(options => options.TrackStatistics = true);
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
                                {"ithuba.oms.api.utilities", "" }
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
        }

        public static void ConfigureAppBuilder(this IApplicationBuilder app, IWebHostEnvironment env, AdminApiConfiguration adminApiConfiguration)
        {
            app.AddForwardHeaders();
            app.UseCookiePolicy();
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }
            app.UseHttpsRedirection();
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
            app.UseResponseCompression();
            app.UseAuthorization();
            app.Use(async (context, next) =>
            {
                context.Response.GetTypedHeaders().CacheControl =
                    new Microsoft.Net.Http.Headers.CacheControlHeaderValue()
                    {
                        Public = true,
                        MaxAge = TimeSpan.FromSeconds(10)
                    };
                context.Response.Headers[Microsoft.Net.Http.Headers.HeaderNames.Vary] =
                    new string[] { "Accept-Encoding" };

                await next();
            });
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("{client}/{restype}/{filename}", async context =>
                {
                    string contentType = string.Empty, fullPath = string.Empty;

                    if (!TryGetLocalFilePath(context, out fullPath, out contentType))
                    {
                        context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                        return;
                    }

                    byte[] fileBytes;
                    using (var fileStream = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 4096, useAsync: true))
                    {
                        fileBytes = new byte[fileStream.Length];
                        await fileStream.ReadAsync(fileBytes, 0, (int)fileStream.Length);
                    }

                    context.Response.ContentType = contentType;
                    context.Response.ContentLength = fileBytes.Length;

                    switch (context.Request?.RouteValues["restype"]?.ToString())
                    {
                        case "i18n":
                        case "data":
                            context.Response.Headers.Add("Content-Security-Policy", "default-src 'self' https://localhost:4200;");
                            break;
                        case "fonts":
                            context.Response.Headers.Add("Content-Security-Policy", "default-src 'self' https://localhost:4200 https://fonts.googleapis.com https://fonts.gstatic.com;font-src 'self' https://fonts.googleapis.com https://fonts.gstatic.com;");
                            break;
                        case "images":
                            context.Response.Headers.Add("Content-Security-Policy", "default-src 'self';img-src 'self' https://localhost:4200;");
                            break;
                        case "scripts":
                            context.Response.Headers.Add("Content-Security-Policy", "default-src 'self';script-src 'self' https://localhost:4200;");
                            break;
                        case "styles":
                            context.Response.Headers.Add("Content-Security-Policy", "default-src 'self';style-src 'self'  https://localhost:4200 'unsafe-inline';");
                            break;
                        default:
                            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                            return;
                    }
                    //context.Response.Headers.Add("Content-Security-Policy", "img-src 'self' https://localhost:4200 https://localhost/oms.media https://localhost:7225");

                    await context.Response.Body.WriteAsync(fileBytes, 0, fileBytes.Length);
                });
            });

            static bool TryGetLocalFilePath(HttpContext context, out string fullPath, out string contentType)
            {
                string? client = context.Request?.RouteValues["client"]?.ToString() ?? string.Empty;
                string? restype = context.Request?.RouteValues["restype"]?.ToString() ?? string.Empty;
                string? filename = context.Request?.RouteValues["filename"]?.ToString() ?? string.Empty;

                fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", client, restype, filename);

                if (!new FileExtensionContentTypeProvider().TryGetContentType(fullPath, out string? ctype))
                {
                    ctype = "application/octet-stream";
                }
                contentType = ctype;

                return File.Exists(fullPath);
            }
        }

        public static void Configure(IApplicationBuilder app, IWebHostEnvironment env, AdminApiConfiguration adminApiConfiguration)
        {
            app.AddForwardHeaders();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint($"{adminApiConfiguration.ApiBaseUrl}/swagger/v1/swagger.json", adminApiConfiguration.ApiName);

                c.OAuthClientId(adminApiConfiguration.OidcSwaggerUIClientId);
                c.OAuthAppName(adminApiConfiguration.ApiName);
                c.OAuthUsePkce();
            });

            app.UseRouting();
            app.UseAuthentication();
            app.UseCors("AllowAllOriginsPolicy");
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
