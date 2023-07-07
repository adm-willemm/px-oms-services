using BuildingBlocks.Infrastructure.MiddlewareManager;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.CaseManagement.Api.Implementation;
using OMS.WMS.CaseManagement.Api.Infrastructure.Repositories;
using OMS.WMS.CaseManagement.Api.Interface;
using Serilog;

namespace OMS.WMS.CaseManagement.Api;


//public static class Program
//{
//    public static async Task Main(string[] args)
//    {
//        await CreateHostBuilder(args).Build().RunAsync();
//    }

//    public static IHostBuilder CreateHostBuilder(string[] args) =>
//        Host.CreateDefaultBuilder(args)
//            .ConfigureWebHostDefaults(webBuilder =>
//            {
//                webBuilder.UseStartup<Startup>();
//            });

//    //public static void Main(string[] args)
//    //{
//    //    var builder = WebApplication.CreateBuilder(args);

//    //    // Add services to the container.

//    //    builder.Services.AddControllers();
//    //    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
//    //    builder.Services.AddEndpointsApiExplorer();
//    //    builder.Services.AddSwaggerGen();

//    //    builder.Services.AddDbContext<WMS.Data.OMSWMSDbContext>(
//    //                        options => options
//    //                        .UseSqlServer(
//    //                                            Environment.GetEnvironmentVariable(Configuration.GetConnectionString("oms-wms-conn"), EnvironmentVariableTarget.Machine)?.Replace("{0}", AppDomain.CurrentDomain.FriendlyName).Replace("\\\\", "\\"))
//    //                                        .EnableDetailedErrors());

//    //    var app = builder.Build();

//    //    // Configure the HTTP request pipeline.
//    //    if (app.Environment.IsDevelopment())
//    //    {
//    //        app.UseSwagger();
//    //        app.UseSwaggerUI();
//    //    }

//    //    app.UseHttpsRedirection();
//    //    app.UseAuthorization();
//    //    app.MapControllers();

//    //    app.Run();
//    //}

//}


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

            //builder.Services.RegisterDatabaseService(builder.Configuration);

            builder.Services.AddMediatR(c => c.RegisterServicesFromAssemblies(System.Reflection.Assembly.GetExecutingAssembly()));

            builder.Services.AddScoped<ICaseManagementRepository, CaseManagementRepository>();
            builder.Services.AddScoped<ICaseManagementService, CaseManagementService>();

            builder.Services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));

            builder.Services.ConfigureServices(builder.Configuration);

            var app = builder.Build();

            //app.UseMiddleware<CSPHeader>();
            //app.Use<ValidationFilterAttribute>();

            app.ConfigureExceptionHandler();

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