using BuildingBlocks.Infrastructure.AttributesManager;
using BuildingBlocks.Infrastructure.Helpers;
using BuildingBlocks.Infrastructure.MiddlewareManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.Validation;
using Microsoft.AspNetCore.Localization;
using Microsoft.OpenApi.Models;
using OMS.WMS.Inventory.Api.Filters;
using OMS.WMS.Inventory.Api.Mapping;
using OMS.WMS.Inventory.Api.Request;
using OMS.WMS.Inventory.Api.Validators;
using OMS.WMS.Inventory.Service.Contract;
using OMS.WMS.Inventory.Service.Service;
using System.Globalization;
using System.Reflection;

namespace OMS.WMS.Inventory.Api
{
    public static class InventoryExtension  
    {
        //public static void ConfigureMapping(this IServiceCollection services)
        //{
        //    services.Configure<ApiBehaviorOptions>(options => { options.SuppressModelStateInvalidFilter = true; });
        //    var mapperConfig = new MapperConfiguration(map =>
        //    {
        //        map.AddProfile<ProductMappingProfile>();
        //    });
        //    services.AddSingleton(mapperConfig.CreateMapper());
        //}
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
                    Title = "Inventory Management API",
                    Version = "v1",
                    Description = "OMS Inventory Management API Services.",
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

            services.AddTransient<IAddonsService, AddonsService>();
            services.AddTransient<IProductService, ProductService>();

            //services.AddMediatR(c => c.RegisterServicesFromAssemblies(System.Reflection.Assembly.GetExecutingAssembly()));

            services.AddMediatR(c => c.RegisterServicesFromAssemblies(Assembly.GetAssembly(typeof(IAddonsService))!));

            services.AddScoped<ValidationFilter>();
            services.AddScoped<ValidateProductExistsFilter>();

            services.AddValidationService<CreateProductRequest, CreateProductValidator>();
            services.AddValidationService<UpdateProductRequest, UpdateProductValidator>();
            services.AddValidationService<DeleteProductRequest, DeleteProductValidator>();

            services.AddValidationServiceFactory();
            services.AddValidationExceptionHandler();

            services.RegisterMapsterConfiguration();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));

            services.RegisterDatabaseService(Configuration);
            services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));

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

            services.AddResponseCaching();

            services.AddAuthorization();

            services.AddRouting(opt => opt.LowercaseUrls = true);
            services.AddHealthChecks();
            services.AddControllers().AddNewtonsoftJson();
        }

        public static void ConfigureAppBuilder(this IApplicationBuilder app, IWebHostEnvironment env)
        {
            HttpContextHelper.Configure(app.ApplicationServices.GetRequiredService<IHttpContextAccessor>());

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
