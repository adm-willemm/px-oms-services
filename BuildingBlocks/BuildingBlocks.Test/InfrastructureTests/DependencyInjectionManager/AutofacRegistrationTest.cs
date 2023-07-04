using Autofac;
using BuildingBlocks.Infrastructure.DependencyInjectionManager;

namespace BuildingBlocks.Test.InfrastructureTests.DependencyInjectionManager;

public class AutofacRegistrationTest
{
    protected ILifetimeScope Scope { get; set; }
    public AutofacRegistrationTest()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<AutofacContainerModule>();
        var container = builder.Build();
        Scope = container.BeginLifetimeScope("");
    }        
}