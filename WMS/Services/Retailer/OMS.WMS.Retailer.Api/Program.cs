using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using FluentValidation;
using FluentValidation.AspNetCore;
using OMS.WMS.Retailer.Service.Core.Implementation;
using OMS.WMS.Retailer.Service.Core.Interfaces;
using OMS.WMS.Retailer.Service.Handler.Retailers;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                ApplicationName = typeof(Program).Assembly.FullName,
                ContentRootPath = Directory.GetCurrentDirectory(),
            });

        // Add services to the container.

        builder.Services.AddHttpContextAccessor();
        builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssemblyContaining<GetRetailerByIdHandler>());
        builder.Services.RegisterDatabaseService(builder.Configuration);
        builder.Services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));
        builder.Services.AddTransient<IRetailerService, RetailerService>();
        builder.Services.AddTransient<ICompanyService, CompanyService>();

        builder.Services.AddControllers();
        builder.Services.AddFluentValidationAutoValidation();
        builder.Services.AddFluentValidationClientsideAdapters();
        builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);

        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        //if (app.Environment.IsDevelopment())
        //{
        //    app.UseSwagger();
        //    app.UseSwaggerUI();
        //}

        app.UseSwagger();
        app.UseSwaggerUI();

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}