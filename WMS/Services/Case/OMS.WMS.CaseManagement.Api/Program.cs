using BuildingBlocks.Infrastructure.MiddlewareManager;
using OMS.WMS.CaseManagement.Api.Infrastructure.Config;
using Serilog;

namespace OMS.WMS.CaseManagement.Api;

public class Program
{
    public static void Main(string[] args) 
    {
        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateBootstrapLogger();

        Log.Information("Starting up");

        Log.Logger = new LoggerConfiguration()
            .WriteTo.Console()
            .CreateBootstrapLogger();

        Log.Information("Starting up");

        try
        {
            var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                ApplicationName = typeof(Program).Assembly.FullName,
                ContentRootPath = Directory.GetCurrentDirectory(),
            });

     
            builder.Services.ConfigureSwagger();         
            builder.Services.ConfigureServices(builder.Configuration);

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            app.ConfigureAppBuilder(builder.Environment);

            app.MapControllers().RequireCors(builder.Configuration.GetValue<string>("cors-policy"));

            app.Run();
        }
        catch (Exception ex) when (ex.GetType().Name == "StopTheHostException")
        {
        }
        finally
        {
            Log.Information("Shut down complete");
            Log.CloseAndFlush();
        }
    }
}