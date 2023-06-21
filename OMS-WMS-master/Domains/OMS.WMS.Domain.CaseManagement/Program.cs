
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace OMS.WMS.Domain.CaseManagement
{
    public static class Program
    {
        public static async Task Main(string[] args)
        {
            await CreateHostBuilder(args).Build().RunAsync();
        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseStartup<Startup>();
                });
        
        //public static void Main(string[] args)
        //{
        //    var builder = WebApplication.CreateBuilder(args);

        //    // Add services to the container.

        //    builder.Services.AddControllers();
        //    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        //    builder.Services.AddEndpointsApiExplorer();
        //    builder.Services.AddSwaggerGen();

        //    builder.Services.AddDbContext<WMS.Data.OMSWMSDbContext>(
        //                        options => options
        //                        .UseSqlServer(
        //                                            Environment.GetEnvironmentVariable(Configuration.GetConnectionString("oms-wms-conn"), EnvironmentVariableTarget.Machine)?.Replace("{0}", AppDomain.CurrentDomain.FriendlyName).Replace("\\\\", "\\"))
        //                                        .EnableDetailedErrors());

        //    builder.Services.AddScoped<Data.Repositories.ICaseManagementRepository, Data.Repositories.CaseManagementRepository>();
        //    builder.Services.AddScoped<Data.Commands.IActionCaseCommandHandler, Data.Commands.ActionCaseCommandHandler>();
        //    builder.Services.AddScoped<Data.Commands.ICreateCaseCommandHandler, Data.Commands.InsertCaseCommandHandler>();
        //    builder.Services.AddScoped<Data.Commands.IUpdateCaseCommandHandler, Data.Commands.UpdateCaseCommandHandler>();
        //    builder.Services.AddScoped<Data.Commands.IDeleteCaseCommandHandler, Data.Commands.DeleteCaseCommandHandler>();

        //    var app = builder.Build();

        //    // Configure the HTTP request pipeline.
        //    if (app.Environment.IsDevelopment())
        //    {
        //        app.UseSwagger();
        //        app.UseSwaggerUI();
        //    }

        //    app.UseHttpsRedirection();
        //    app.UseAuthorization();
        //    app.MapControllers();

        //    app.Run();
        //}

    }
}