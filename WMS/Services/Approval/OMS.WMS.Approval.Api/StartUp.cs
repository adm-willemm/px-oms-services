using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Serilog;
using HealthChecks.UI.Client;
using FluentValidation;
using FluentValidation.AspNetCore;

using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using BuildingBlocks.Infrastructure.MappingManager;
using BuildingBlocks.Domain.Constants;

namespace OMS.WMS.Approval.Api
{
    public class StartUp
    {
        protected readonly IConfiguration _config;
        public StartUp(IConfiguration configuration)
        {
            Log.Logger = new LoggerConfiguration().ReadFrom.Configuration(configuration).CreateLogger();
            _config = configuration;
        }

        public IConfiguration Configuration { get; set; }

        public void ConfigureServices(IServiceCollection services)
        {
            services.AddDefaultCorsPolicy();
            services.AddControllers();
            services.AddHealthChecks();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            services.AddEndpointsApiExplorer();
            services.AddEndpointsApiExplorer();
            services.AddDefaultSwaggerGen("Ithuba Approval Services", "Ithuba API Services");

        }
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseDefaultSwaggerService("Ithuba Approval Services API");

            app.UseHttpsRedirection();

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
