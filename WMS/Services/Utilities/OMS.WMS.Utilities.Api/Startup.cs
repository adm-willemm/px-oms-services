using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Configuration;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.StaticFiles;
using System.IO.Compression;
using System.Net;

namespace OMS.WMS.Utilities.Api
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
        }
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {                                               
        }
    }
}
