using Microsoft.EntityFrameworkCore;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;

namespace OMS.WMS.CaseManagement.Api
{
    public class Startup
    {
        public Startup(IConfiguration config)
        {
            Configuration = config;
        }

        public IConfiguration Configuration { get; set; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();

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
            services.AddSwaggerGen();

            services.AddDbContext<WMS.Data.OMSWMSDbContext>(
                                options => options
                                                .UseSqlServer(
                                                    Environment.GetEnvironmentVariable(Configuration.GetConnectionString("oms-wms-conn"), EnvironmentVariableTarget.Machine)?.Replace("{0}", AppDomain.CurrentDomain.FriendlyName).Replace("\\\\", "\\"))
                                                .EnableDetailedErrors());

            services.AddScoped<ICaseManagementRepository, CaseManagementRepository>();
            services.AddScoped<IActionCaseCommandHandler, ActionCaseCommandHandler>();
            services.AddScoped<ICreateCaseCommandHandler, InsertCaseCommandHandler>();
            services.AddScoped<IUpdateCaseCommandHandler, UpdateCaseCommandHandler>();
            services.AddScoped<IDeleteCaseCommandHandler, DeleteCaseCommandHandler>();
        }
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseRouting();

            app.UseCors();

            app.UseHttpsRedirection();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers().RequireCors(Configuration.GetValue<string>("cors-policy"));
            });
        }
    }
}
