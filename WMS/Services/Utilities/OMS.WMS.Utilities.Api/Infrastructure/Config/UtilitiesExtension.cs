using BuildingBlocks.Infrastructure.AttributesManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using BuildingBlocks.Infrastructure.ValidationManager.Interface;
using BuildingBlocks.Infrastructure.ValidationManager.Manager;
using Microsoft.OpenApi.Models;
using OMS.WMS.Utilities.Api.Contract;
using OMS.WMS.Utilities.Api.DTO.Request.Document;
using OMS.WMS.Utilities.Api.Infrastructure.Validators;
using OMS.WMS.Utilities.Api.Service;

namespace OMS.WMS.Utilities.Api.Infrastructure.Config
{
    public static class UtilitiesExtension
    {
        public static void ConfigureServices(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddHttpContextAccessor();

            services.RegisterMapsterConfiguration();

            services.AddSingleton<ICreateUpdateQuery, BaseQuery>();
            services.AddSingleton<IGetQuery, BaseQuery>();


            services.AddMediatR(c => c.RegisterServicesFromAssemblies(System.Reflection.Assembly.GetExecutingAssembly()));

            services.AddScoped<ValidationFilterAttribute>();

            services.AddValidationService<DocumentsUploadDto, DocumentsUploadValidator>();
            services.AddScoped<IFileProvider, PhysicalFileProvider>();

            services.AddValidationServiceFactory();
            services.AddValidationExceptionHandler();


            services.AddScoped(typeof(IValidationService<>), typeof(ValidationService<>));
            services.AddScoped<IDocumentManagementService, DocumentManagementService>();

            services.AddControllers().AddNewtonsoftJson();

            services.AddControllers();

            services.AddCors(options =>
            {
                options.AddPolicy(name: Configuration.GetValue<string>("cors-policy"),
                                  policy =>
                                  {
                                      policy.AllowAnyOrigin()
                                            .AllowAnyHeader()
                                            .AllowAnyMethod();
                                      //policy.WithOrigins("https://localhost:4200");
                                      //policy.SetIsOriginAllowed(host =>
                                      //{
                                      //    try
                                      //    {
                                      //        return true;
                                      //    }
                                      //    catch (Exception ex)
                                      //    {
                                      //        throw;
                                      //    }
                                      //});
                                  });
            });

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Utilities Management API", Version = "v1" });
            });

            services.AddControllers().AddNewtonsoftJson();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();
        }
        public static void ConfigureAppBuilder(this IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Configure the HTTP request pipeline.
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            app.UseAuthorization();

            app.UseCors();

        }
    }
}
