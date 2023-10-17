using BuildingBlocks.Infrastructure;

namespace OMS.WMS.StockTicket.Api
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

           
         
            services.AddControllers().AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore;
            });

            services.AddAutoMapper(typeof(MappingProfile));
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            //services.AddDbContext<Data.OMSWMSDbContext>(
            //                    options => options
            //                                    .UseSqlServer(
            //                                        Environment.GetEnvironmentVariable(Configuration.GetConnectionString("oms-wms-conn"), EnvironmentVariableTarget.Machine)?.Replace("{0}", AppDomain.CurrentDomain.FriendlyName).Replace("\\\\", "\\"))
            //                                    .EnableDetailedErrors());

            services.RegisterDatabaseService(this.Configuration);

            services.AddScoped<Services.StockTicketService.IStockTicketService, Services.StockTicketService.StockTicketService>();
            services.AddScoped<Services.StockTicketService.IWorkflowService, Services.StockTicketService.WorkflowService>();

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
            app.UseHttpsRedirection();
            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}