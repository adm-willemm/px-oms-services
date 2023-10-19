using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.MappingManager;
using BuildingBlocks.Infrastructure.Middleware;
using Newtonsoft.Json;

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
            
            services.AddControllers();
          
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(options=>
            {
                options.DocumentFilter<SwaggerDocExcludeFilter>();
            });
            services.AddMapster(maxDepth: 2, withPreserve: true);


            services.RegisterDatabaseService(this.Configuration);

            services.AddScoped<Services.StockTicketService.IWorkflowService, Services.StockTicketService.WorkflowService>();
            services.AddScoped<Services.StockTicketService.IStockTicketService, Services.StockTicketService.StockTicketService>();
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