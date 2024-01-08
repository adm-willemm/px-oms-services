using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.MappingManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.Validation;
using System.Globalization;
using System.IO.Compression;
using System.Net;
using System.Text.Json.Serialization;

using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.ResponseCompression;
using HealthChecks.UI.Client;
using FluentValidation.AspNetCore;

using Serilog;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.AttributesManager;
using BuildingBlocks.Infrastructure;
using Microsoft.Extensions.FileProviders;
using System.Reflection;
using FluentValidation;
using BuildingBlocks.Domain.Constants;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Email.Service.Core.Interfaces;
using OMS.WMS.Email.Service.Core.Implementation;
using OMS.WMS.Email.Service.Command;

namespace OMS.WMS.Email.Api
{
    public class Startup
    {
        protected readonly IConfiguration _config;
        public Startup(IConfiguration configuration)
        {
            Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();
            _config = configuration;
        }

        public IConfiguration Configuration { get; set; }

        public void ConfigureServices(IServiceCollection services)
        {
            var config = _config.GetSection("IdentityConfig");
            var emailConfig = _config.GetSection("EmailSettings");

            services.Configure<IdentityConfig>(config);
            services.AddHttpContextAccessor();
            services.AddHttpClient();

            services.AddResponseCaching();

            IdentityConfig readconfig = config.Get<IdentityConfig>();


            services.RegisterDatabaseService(_config);
            services.AddMapster(maxDepth: 2, withPreserve: false);
            services.AddMediatR(c => c.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(IEmailService))!));
            services.AddTransient(typeof(IRepositoryService<>), typeof(RepositoryService<>));
            services.AddSingleton<ICreateUpdateQuery, BaseQuery>();
            services.AddSingleton<IGetQuery, BaseQuery>();
            services.AddSingleton<IReportManager, ReportManager>();            
            services.AddTransient<IEmailService, EmailService>();

            services.AddScoped<ValidationFilter>();            

            services.AddValidationServiceFactory();
            services.AddValidationExceptionHandler();


            services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
            //services.AddScoped<Service.Services.IDocumentService, Service.Services.DocumentService>();
            //services.AddScoped<IDocumentManagementService, Service.Service.DocumentManagementService>();

            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });

            services.AddControllers();

            //services.AddMediatR(c => c.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(IDocumentManagementService))!));


            services.AddDefaultCorsPolicy();
            //var adminConfigSection = _config.BindConfigSection<AdminConfiguration>();
            //if (adminConfigSection.UseCors)
            //{
            //    services.AddDefaultCorsPolicy();
            //}

            //services.AddSingleton<ITempDataProvider, CookieTempDataProvider>();
            services.AddFluentEmail(_config);

            services.AddResponseCaching(
                                    options =>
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


            services.AddDefaultSwaggerGen("Ithuba Utilities Services", "Ithuba API Services");
            services.AddMemoryCache(options => options.TrackStatistics = true);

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

            services
                .AddControllers(options =>
                {
                    options.CacheProfiles.Add(
                        CacheConstants.DefaultCachePolicyName, new CacheProfile
                        {
                            Duration = 3600,
                            Location = ResponseCacheLocation.Client,
                            NoStore = false
                        });
                })
                .AddJsonOptions(options =>
                {
                    options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                    options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
                });

            services.AddEndpointsApiExplorer();


        }
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            //var securityConfigSection = Configuration.BindConfigSection<SecurityConfiguration>();

            app.UseCookiePolicy();
            //app.AddForwardHeaders();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //if (securityConfigSection.UseHsts)
            //{
            //app.UseHsts();
            //}

            app.UseCors(GlobalConstants.DefaultCorsPolicyName);
            //if (Configuration.BindConfigSection<AdminConfiguration>().UseCors)
            //{
            //    app.UseCors(GlobalConstants.DefaultCorsPolicyName);
            //}

            app.UseDefaultSwaggerService("Ithuba Utilities Services API");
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
            app.UseResponseCompression();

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
                endpoints.MapHealthChecks("/health", new HealthCheckOptions
                {
                    AllowCachingResponses = false,
                    Predicate = _ => true,
                    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
                });
                endpoints.MapControllers();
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
    }
}
