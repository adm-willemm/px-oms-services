using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OMS.WMS.Data;

namespace BuildingBlocks.Infrastructure;

public static class DatabaseExtension
{
    public static IServiceCollection RegisterDatabaseService(this IServiceCollection serviceCollection, IConfiguration configuration)
    {
        //var connectionString = Environment.GetEnvironmentVariable(configuration.GetConnectionString("oms-wms-conn"), EnvironmentVariableTarget.Machine)?.Replace("{0}", AppDomain.CurrentDomain.FriendlyName).Replace("\\\\", "\\");
        var connectionString = configuration.GetConnectionString("oms-wms-conn");

        if (string.IsNullOrEmpty(connectionString)) throw new ArgumentNullException();
        serviceCollection.AddDbContext<OMSWMSDbContext>(options => options.UseSqlServer(connectionString).EnableDetailedErrors());
        return serviceCollection;
    }
}