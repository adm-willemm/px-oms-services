using Microsoft.Extensions.Diagnostics.HealthChecks;
using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.MappingManager;
using FluentValidation;
using FluentValidation.AspNetCore;
//using Service.Handler.Retailers;
//using Service.Core.Implementation;
//using Service.Core.Interfaces;
using System.Text.Json.Serialization;
using OMS.WMS.StockTicket.Service.Implementation;
using OMS.WMS.StockTicket.Service.Interface;
using BuildingBlocks.Domain.Constants;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;
using System.Globalization;
using OMS.WMS.StockTicket.Service.Handler.StockTicket;
using OMS.WMS.StockTicket.Service.Handler.StockTicketItem;

namespace OMS.WMS.StockTicket.API.New
{
    public class StartUp
    {
        protected readonly IConfiguration _config;
        public StartUp(IConfiguration configuration)
        {
            _config = configuration;
        }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddHttpContextAccessor();
            services.AddResponseCaching();
            services.AddDefaultCorsPolicy();
            services.RegisterDatabaseService(_config);
            services.AddMapster(maxDepth: 2, withPreserve: false);
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetAllStockTicketsHandler>());
            services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));
            services.AddTransient<IStockTicketService, StockTicketService>();
            services.AddTransient<IWorkFlowService, WorkFlowService>();
            services.AddTransient<IReportManager, ReportManager>();
            services.AddAuthorization();

            services.AddFluentValidationAutoValidation();
            services.AddFluentValidationClientsideAdapters();
            services.AddValidatorsFromAssembly(typeof(Program).Assembly);
            services.AddRouting(opt => opt.LowercaseUrls = true);
            services.AddHealthChecks();
            services.AddControllers().AddJsonOptions(options =>
            {
                options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
                options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            });


            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddDefaultSwaggerGen("Ithuba Questionnaire Services", "Ithuba API Services");
        }
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Configure the HTTP request pipeline.
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
            }

            app.UseDefaultSwaggerService("Ithuba Questionnaire Services API");
            app.ConfigureExceptionHandler();
            var supportedCultures = new[] { new CultureInfo("en-GB"), new CultureInfo("en-US") };
            app.UseRequestLocalization(new RequestLocalizationOptions
            {
                DefaultRequestCulture = new RequestCulture("en-GB"),
                SupportedCultures = supportedCultures,
                SupportedUICultures = supportedCultures,
            });

            app.UseRouting();
            //app.UseHttpsRedirection();
            app.UseResponseCaching();
            app.UseAuthorization();
            app.UseCors(GlobalConstants.DefaultCorsPolicyName);
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapHealthChecks("/health", new HealthCheckOptions
                {
                    AllowCachingResponses = false,
                    Predicate = _ => true,
                    ResponseWriter = UIResponseWriter.WriteHealthCheckUIResponse,
                });
                endpoints.MapControllers();
            });
        }

    }
}
