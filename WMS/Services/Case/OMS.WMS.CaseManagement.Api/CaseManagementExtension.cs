using BuildingBlocks.Infrastructure.AttributesManager;
using BuildingBlocks.Infrastructure.MiddlewareManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using BuildingBlocks.Infrastructure.Validation;
using Microsoft.AspNetCore.Localization;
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

        public static void ConfigureSwagger(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Case Management API",
                    Version = "v1",
                    Description = "OMS Case Management API Services.",
                    Contact = new OpenApiContact
                    {
                        Name = "iThuba."
                    },
                });
                c.ResolveConflictingActions(apiDescriptions => apiDescriptions.First());
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme."
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });
        }

        public static void ConfigureServices(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddHttpContextAccessor();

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

            services.AddControllers().AddNewtonsoftJson();

            services.AddControllers();

            services.AddCors(options =>
            {
                //options.AddPolicy(name: Configuration.GetValue<string>("cors-policy"),
                //                  policy =>
                //                  {
                //                      policy.AllowAnyOrigin()
                //                            .AllowAnyHeader()
                //                            .AllowAnyMethod();
                //                      //policy.WithOrigins("https://localhost:4200");
                //                      //policy.SetIsOriginAllowed(host =>
                //                      //{
                //                      //    try
                //                      //    {
                //                      //        return true;
                //                      //    }
                //                      //    catch (Exception ex)
                //                      //    {
                //                      //        throw;
                //                      //    }
                //                      //});
                //                  });

                options.AddPolicy(name: "AllowAllReq",
                                 policy =>
                                 {
                                     policy.AllowAnyOrigin()
                                           .AllowAnyHeader()
                                           .AllowAnyMethod();
                                 });
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
        }

        public static void ConfigureAppBuilder(this IApplicationBuilder app, IWebHostEnvironment env)
        {
            var myAllowedOrigins = "_myAllowedOrigins";
            // Configure the HTTP request pipeline.
            app.UseSwagger();
            app.UseSwaggerUI();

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

            app.UseAuthorization();
        }
    }
}
