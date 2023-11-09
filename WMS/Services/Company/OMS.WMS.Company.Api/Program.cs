using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.MappingManager;
using BuildingBlocks.Infrastructure.Middleware;
using BuildingBlocks.Infrastructure.Report;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using HealthChecks.UI.Client;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Localization;
using OMS.WMS.Company.Api.Middleware;
using OMS.WMS.Company.Service.Core.Implementation;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Handler.Retailers;

namespace OMS.WMS.Company.Api;

public class Program
{
    public static async Task Main(string[] args)
        => await CreateHostBuilder(args).Build().RunAsync();
    public static IHostBuilder CreateHostBuilder(string[] args)
        => Host.CreateDefaultBuilder(args)
                    .ConfigureWebHostDefaults(webBuilder =>
                    {
                        webBuilder.UseStartup<StartUp>();
                    });
}
