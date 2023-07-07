using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Implementation;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

namespace OMS.WMS.CaseManagement.Api
{
    public static class CaseManagementExtension
    {
        public static void ConfigureServices(this IServiceCollection services, IConfiguration Configuration)
        {
            services.AddHttpContextAccessor();

            //services.AddDbContext<Data.OMSWMSDbContext>(
            //        options => options
            //                        .UseSqlServer(
            //                            Environment.GetEnvironmentVariable(Configuration.GetConnectionString("oms-wms-conn"), EnvironmentVariableTarget.Machine)?.Replace("{0}", AppDomain.CurrentDomain.FriendlyName).Replace("\\\\", "\\"))
            //                        .EnableDetailedErrors());

            services.RegisterDatabaseService(Configuration);

            services.AddScoped<IGetQuery, BaseQuery>();
            services.AddScoped<ICaseManagementRepository, CaseManagementRepository>();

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
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Case Management API", Version = "v1" });
            });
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

            app.UseCors();

            app.UseHttpsRedirection();

            app.UseAuthentication();
            app.UseAuthorization();
        }
    }
}
