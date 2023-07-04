using Autofac;

namespace OMS.WMS.Retailer.Service.DependencyInjectionManager;

public class AutofacContainerModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterAssemblyTypes(typeof(IAutoDependencyCore).Assembly)
            .AssignableTo<IAutoDependencyCore>()
            .As<IAutoDependencyCore>()
            .AsImplementedInterfaces().InstancePerLifetimeScope();

        base.Load(builder);
    }
}