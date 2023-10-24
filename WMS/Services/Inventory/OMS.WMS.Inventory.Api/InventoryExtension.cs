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
            services.Configure<IdentityConfig>(Configuration.GetSection("IdentityConfig"));
            services.AddHttpContextAccessor();
            //services.AddTransient<HttpContextHelper>();
            services.AddHttpClient();

            var config = Configuration.GetSection("IdentityConfig");
            IdentityConfig readconfig = config.Get<IdentityConfig>();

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

            services.ConfigureSwaggerUI("Inventory Management API", "v1", "OMS Inventory Management API Services.", new OpenApiContact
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
