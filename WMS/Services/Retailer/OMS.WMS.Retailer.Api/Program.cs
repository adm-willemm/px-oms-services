using Autofac;
using Autofac.Extensions.DependencyInjection;
using BuildingBlocks.Infrastructure;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using OMS.WMS.Retailer.Service.DependencyInjectionManager;
using OMS.WMS.Retailer.Service.MediatR;
using OMS.WMS.Retailer.Service;
using BuildingBlocks.Infrastructure.RepositoryManager.EfCore.Services;
using FluentValidation.AspNetCore;
using FluentValidation;

internal class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
            {
                ApplicationName = typeof(Program).Assembly.FullName,
                ContentRootPath = Directory.GetCurrentDirectory(),
            });

        // Add services to the container.
        builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory())
           .ConfigureContainer<ContainerBuilder>(builder =>
           {
               builder.RegisterModule(new AutofacContainerModule());
           });

        builder.Services.RegisterDatabaseService(builder.Configuration);
        builder.Services.AddMediatR(typeof(MediatREntrypoint).Assembly);
        builder.Services.AddScoped(typeof(IRepositoryService<>), typeof(RepositoryService<>));

        builder.Services.AddControllers();
        builder.Services.AddFluentValidationAutoValidation();
        builder.Services.AddFluentValidationClientsideAdapters();
        builder.Services.AddValidatorsFromAssembly(typeof(Program).Assembly);
      
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();


        app.MapControllers();

        app.Run();
    }
}