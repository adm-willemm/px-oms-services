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
using System.Text.Json;
using OMS.WMS.Company.Api.Middleware;
using OMS.WMS.Company.Service.Core.Implementation;
using OMS.WMS.Company.Service.Core.Interfaces;
using OMS.WMS.Company.Service.Handler.Retailers;
using Serilog;
using System.Globalization;
using System.Text.Json.Serialization;

Log.Logger = new LoggerConfiguration()
.WriteTo.Console()
.CreateBootstrapLogger();

Log.Information("Starting up");

var myAllowedOrigins = "_myAllowedOrigins";
try
{
    var builder = WebApplication.CreateBuilder(new WebApplicationOptions
    {
        ApplicationName = typeof(Program).Assembly.FullName,
        ContentRootPath = Directory.GetCurrentDirectory(),
    });

    // Add services to the container.

    builder.Services.AddHttpContextAccessor();
    builder.Services.AddResponseCaching();
    builder.Services.AddCors(options =>
    {
        options.AddPolicy(name: myAllowedOrigins,
        builder =>
        {
            builder
                .SetIsOriginAllowed(origin =>
                {
                    try
                    {
                        //  todo: implement cors policy
                        return true;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                })
                .AllowAnyMethod()
                .AllowAnyHeader()
                .WithMethods("GET", "POST", "OPTIONS");
        });
    });
    builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetRetailerByIdHandler>());
    builder.Services.RegisterDatabaseService(builder.Configuration);
    builder.Services.AddMapster(maxDepth: 2, withPreserve: false);
    builder.Services.AddScoped<OMS.WMS.Utilities.Service.Services.IDocumentService, OMS.WMS.Utilities.Service.Services.DocumentService>();
    builder.Services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));
    builder.Services.AddTransient<IRetailerService, RetailerService>();
    builder.Services.AddTransient<ICompanyService, CompanyService>();
    builder.Services.AddTransient<IContactService, ContactService>();
    builder.Services.AddTransient<IRetailerUtilityService, RetailerUtilityService>();
    builder.Services.AddTransient<ICompanyUtilityService, CompanyUtilityService>();
    builder.Services.AddTransient<IRetailerNoteService, RetailerNoteService>();
    builder.Services.AddTransient<ISupplierService, SupplierService>();
    builder.Services.AddTransient<IRegionService, RegionService>();
    builder.Services.AddTransient<IReportManager, ReportManager>();

    builder.Services.AddAuthorization();

    builder.Services.AddFluentValidationAutoValidation();
    builder.Services.AddFluentValidationClientsideAdapters();
    builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
    builder.Services.AddRouting(opt => opt.LowercaseUrls = true);
    builder.Services.AddHealthChecks();
    builder.Services.AddControllers().AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
    });

    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerService();

    var app = builder.Build();

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseDeveloperExceptionPage();
    }
    app.UseSwaggerService();
    app.ConfigureExceptionHandler();
    var supportedCultures = new[] { new CultureInfo("en-GB"), new CultureInfo("en-US") };
    app.UseRequestLocalization(new RequestLocalizationOptions
    {
        DefaultRequestCulture = new RequestCulture("en-GB"),
        SupportedCultures = supportedCultures,
        SupportedUICultures = supportedCultures,
    });

    app.UseRouting();
    app.UseCors(myAllowedOrigins);
    //app.UseHttpsRedirection();
    app.UseResponseCaching();

    app.UseAuthorization();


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

    app.Run();
}


catch (Exception ex)
{
    string type = ex.GetType().Name;
    if (type.Equals("StopTheHostException", StringComparison.Ordinal))
    {
        throw;
    }

    Log.Fatal(ex, "Unhandled exception");
}
finally
{
    Log.Information("Shut down complete");
    Log.CloseAndFlush();
}
