using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using BuildingBlocks.Infrastructure.Validation;
using Microsoft.AspNetCore.Localization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OMS.WMS.Utilities.Api.Validators;
using OMS.WMS.Utilities.Service.Config;
using OMS.WMS.Utilities.Service.Service;
using OMS.WMS.Utilities.Service.Services;
using System.Globalization;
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
            var config = Configuration.GetSection("IdentityConfig");

            services.Configure<IdentityConfig>(config);
            services.AddHttpContextAccessor();
            services.AddHttpClient();

            IdentityConfig readconfig = config.Get<IdentityConfig>();

            //services.RegisterMapsterConfiguration();

            services.AddSingleton<ICreateUpdateQuery, BaseQuery>();
            services.AddSingleton<IGetQuery, BaseQuery>();
            services.AddSingleton<IReportManager, ReportManager>();


            services.RegisterDatabaseService(Configuration);
            services.AddScoped<IDocumentService, DocumentService>();
            //services.AddMediatR(c => c.RegisterServicesFromAssemblies(System.Reflection.Assembly.GetExecutingAssembly()));

            services.AddScoped<ValidationFilter>();

            services.AddValidationService<DocumentsUploadRequest, DocumentsUploadValidator>();
            services.AddScoped<IFileProvider, PhysicalFileProvider>();

            services.AddValidationServiceFactory();
            services.AddValidationExceptionHandler();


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

            services.AddResponseCaching();

            services.ConfigureSwaggerUI("Utilities Management API", "v1", "OMS Utilities Management API Services.", new OpenApiContact
            {
                Name = "iThuba."
            });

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
            services.AddRouting(opt => opt.LowercaseUrls = true);
            services.AddHealthChecks();
        }

        public static void ConfigureAppBuilder(this IApplicationBuilder app, IWebHostEnvironment env)
        {
            HttpContextHelper.Configure(app.ApplicationServices.GetRequiredService<IHttpContextAccessor>());

            var myAllowedOrigins = "_myAllowedOrigins";

            // Configure the HTTP request pipeline.

            app.BuildSwagger();

            app.ConfigureExceptionHandler();
            var supportedCultures = new[] { new CultureInfo("en-GB"), new CultureInfo("en-US") };
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("en-GB"),
                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures,
            });

            app.UseRouting();
            app.UseCors(myAllowedOrigins);
            app.UseHttpsRedirection();
            app.UseResponseCaching();

            // Inside Configure method
            app.UseAuthentication();
            app.UseAuthorization();
        }
    }
}
