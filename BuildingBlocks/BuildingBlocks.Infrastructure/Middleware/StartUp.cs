using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

using BuildingBlocks.Infrastructure.Extensions;
using BuildingBlocks.Infrastructure.MappingManager;
using System.Text.Json.Serialization;

namespace BuildingBlocks.Infrastructure.Middleware;

public class StartUp
{
    #region ctors & declarations

    protected readonly IConfiguration _config;
    public StartUp(IConfiguration configuration)
    {
        _config = configuration;
    }

    #endregion
    #region startup implementation

    public void ConfigureServices(IServiceCollection services)
    {
    }
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
    }

    #endregion
}
