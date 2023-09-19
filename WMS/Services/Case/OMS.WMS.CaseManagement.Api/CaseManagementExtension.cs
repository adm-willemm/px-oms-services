using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.AttributesManager;
using BuildingBlocks.Infrastructure.Helpers;
using BuildingBlocks.Infrastructure.MiddlewareManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.Token;
using BuildingBlocks.Infrastructure.Validation;
using Microsoft.AspNetCore.Localization;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using OMS.WMS.CaseManagement.Api.Validators;
using System.Globalization;
using System.Reflection;

namespace OMS.WMS.CaseManagement.Api
{
    public static class CaseManagementExtension
    {
        public static void AddValidationExceptionHandler(this IServiceCollection services)
        {
            services.AddScoped<IValidationExceptionHandler, ValidationExceptionHandler>();
        }

        public static void ConfigureServices(this IServiceCollection services, IConfiguration Configuration)
        {
            services.Configure<IdentityConfig>(Configuration.GetSection("IdentityConfig"));
            services.AddHttpContextAccessor();
            services.AddHttpClient();

            var config = Configuration.GetSection("IdentityConfig");
            IdentityConfig readconfig = config.Get<IdentityConfig>();

            services.AddTransient<ICreateUpdateQuery, BaseQuery>();
            services.AddTransient<IGetQuery, BaseQuery>();

            //services.AddMediatR(c => c.RegisterServicesFromAssemblies(System.Reflection.Assembly.GetExecutingAssembly()));

            services.AddMediatR(c => c.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(ICaseManagementService))!));

            services.AddScoped<ValidationFilter>();

            services.AddValidationService<CreateCaseDto, CreateCaseValidator>();
            services.AddValidationService<UpdateCaseDto, UpdateCaseValidator>();
            services.AddValidationService<AssignCaseDto, AssignCaseValidator>();
            services.AddValidationService<AddCaseNoteDto, AddCaseNoteValidator>();
            services.AddValidationService<UpdateCaseNoteDto, UpdateCaseNoteValidator>();
            services.AddValidationService<DeleteCaseNoteDto, DeleteCaseNoteValidator>();
            services.AddValidationService<DeleteCaseDto, DeleteCaseValidator>();

            services.AddValidationServiceFactory();
            services.AddValidationExceptionHandler();

            services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
            services.AddScoped<ICaseManagementService, CaseManagementService>();
            services.AddScoped<ICrmAddOnsService, CrmAddOnsService>();
            services.AddScoped<ICrmTeamService, CrmTeamService>();
            services.AddScoped<ICrmPersonService, CrmPersonService>();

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

            services.ConfigureSwaggerUI("Case Management API", "v1", "OMS Case Management API Services.", new OpenApiContact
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
            services.AddControllers().AddNewtonsoftJson();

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
