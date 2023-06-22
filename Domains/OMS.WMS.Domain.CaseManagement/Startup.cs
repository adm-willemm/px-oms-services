using Microsoft.EntityFrameworkCore;

namespace OMS.WMS.Domain.CaseManagement
{
    public class Startup
    {
        public Startup(IConfiguration config)
        {
            this.Configuration = config;
        }

        public IConfiguration Configuration { get; set; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();

            services.AddControllers();
            services.AddAutoMapper(typeof(MappingProfile));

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

            services.AddScoped<Data.Repositories.ICaseManagementRepository, Data.Repositories.CaseManagementRepository>();
            services.AddScoped<Data.Commands.IActionCaseCommandHandler, Data.Commands.ActionCaseCommandHandler>();
            services.AddScoped<Data.Commands.ICreateCaseCommandHandler, Data.Commands.InsertCaseCommandHandler>();
            services.AddScoped<Data.Commands.IUpdateCaseCommandHandler, Data.Commands.UpdateCaseCommandHandler>();
            services.AddScoped<Data.Commands.IDeleteCaseCommandHandler, Data.Commands.DeleteCaseCommandHandler>();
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
