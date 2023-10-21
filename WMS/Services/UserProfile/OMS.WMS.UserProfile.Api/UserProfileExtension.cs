using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.Helpers;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.Token;
using BuildingBlocks.Infrastructure.Validation;
using Microsoft.AspNetCore.Localization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OMS.WMS.UserProfile.Api.Mapping;
using OMS.WMS.UserProfile.Service.Contract;
using OMS.WMS.UserProfile.Service.Service;
using System.Globalization;
using System.Reflection;
using System.Text.Json.Serialization;

namespace OMS.WMS.UserProfile.Api
{
    public static class UserProfileExtension
    {
        public static void AddValidationExceptionHandler(this IServiceCollection services)
        {
            services.AddScoped<IValidationExceptionHandler, ValidationExceptionHandler>();
        }

        public static void ConfigureServices(this IServiceCollection services, IConfiguration Configuration)
        {
            var config = Configuration.GetSection("IdentityConfig");
            IdentityConfig readconfig = config.Get<IdentityConfig>();

            services.Configure<IdentityConfig>(config);
            services.AddHttpContextAccessor();
            services.AddHttpClient();

            services.AddTransient<ICreateUpdateQuery, BaseQuery>();
            services.AddTransient<IGetQuery, BaseQuery>();

            services.AddMediatR(c => c.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(IPersonService))!));

            services.AddScoped<ValidationFilter>();

            services.AddValidationServiceFactory();
            services.AddValidationExceptionHandler();

            services.RegisterMapsterConfiguration();

            services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
            services.AddScoped<IPersonService, PersonService>();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();

            services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
            services.AddScoped<ITokenManager, TokenManager>();

            services.RegisterDatabaseService(Configuration);
            services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));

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

            services.ConfigureSwaggerUI("User Profile API", "v1", "OMS User Profile API Services.", new OpenApiContact
            {
                Name = "iThuba."
            });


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
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.Preserve;
            });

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

            //app.UseMiddleware<AuthorizationMiddleware>();
            app.UseAuthentication();
            app.UseAuthorization();
        }
    }
}
