using BuildingBlocks.Domain.Models.Configuration;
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
using OMS.WMS.CaseManagement.Api.Mapping;
using OMS.WMS.CaseManagement.Api.Validators;
using System.Globalization;
using System.Reflection;
using System.Text.Json.Serialization;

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
            var config = Configuration.GetSection("IdentityConfig");
            IdentityConfig readconfig = config.Get<IdentityConfig>();

            services.Configure<IdentityConfig>(config);
            services.AddHttpContextAccessor();
            //services.AddTransient<HttpContextHelper>();
            services.AddHttpClient();
            //services.AddTransient<ICreateUpdateQuery, BaseQuery>();
            services.AddTransient<IGetQuery, BaseQuery>();
            services.AddMediatR(c => c.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(ICrmCaseService))!));

            services.RegisterDatabaseService(Configuration);
            services.AddScoped<Utilities.Service.Services.IDocumentService, Utilities.Service.Services.DocumentService>();
            services.AddScoped<ValidationFilter>();
            services.AddScoped<ValidateCaseExistsFilter>();
            services.AddScoped<ValidateCaseNoteExistsFilter>();
            services.AddScoped<ValidateJobCardExistsFilter>();

            services.AddValidationService<CreateCaseRequest, CreateCaseValidator>();
            services.AddValidationService<UpdateCaseRequest, UpdateCaseValidator>();
            services.AddValidationService<AssignCaseToTeamRequest, AssignCaseToTeamValidator>();
            services.AddValidationService<AssignCaseToUserRequest, AssignCaseToUserValidator>();
            services.AddValidationService<AddCaseNoteRequest, AddCaseNoteValidator>();
            services.AddValidationService<UpdateCaseNoteRequest, UpdateCaseNoteValidator>(); 
            services.AddValidationService<DeleteCaseNoteRequest, DeleteCaseNoteValidator>();
            services.AddValidationService<DeleteCaseRequest, DeleteCaseValidator>();
            services.AddValidationService<UpdateJobCardRequest, UpdateJobCardValidator>();

            services.AddValidationServiceFactory();
            services.AddValidationExceptionHandler();

            services.RegisterMapsterConfiguration();

            services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
            services.AddScoped<ICrmCaseService, CrmCaseService>();
            services.AddScoped<ICrmCaseNoteService, CrmCaseNoteService>();
            services.AddScoped<ICrmAddonsService, CrmAddonsService>();
            services.AddScoped<ICrmTeamService, CrmTeamService>();
            services.AddScoped<IReportManager, ReportManager>();
            services.AddScoped<IJobCardService, JobCardService>();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();

            services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
            services.AddTransient<ITokenManager, TokenManager>();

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

            services.ConfigureSwaggerUI("Case Management API", "v1", "OMS Case Management API Services.", new OpenApiContact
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
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });

            services.AddRouting(opt => opt.LowercaseUrls = true);
            services.AddHealthChecks();
        }

        public static void ConfigureAppBuilder(this IApplicationBuilder app, IWebHostEnvironment env)
        {
            HttpContextHelper.Configure(app.ApplicationServices.GetRequiredService<IHttpContextAccessor>());

            // Configure the HTTP request pipeline.
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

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

            app.UseCors("AllowAllOriginsPolicy");
            app.UseRouting();

            app.UseHttpsRedirection();
            app.UseResponseCaching();

            //app.UseMiddleware<AuthorizationMiddleware>();
            app.UseAuthentication();
            app.UseAuthorization();
        }
    }
}
