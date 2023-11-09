using OMS.WMS.Approval.Api.Configuration;

namespace OMS.WMS.Approval.Api
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.ConfigureServices(builder.Configuration);
            var app = builder.Build();
            var adminApiConfiguration = builder.Configuration.GetSection(nameof(AdminApiConfiguration)).Get<AdminApiConfiguration>();
            app.ConfigureAppBuilder(builder.Environment, adminApiConfiguration);
            app.Run();
        }
    }
}