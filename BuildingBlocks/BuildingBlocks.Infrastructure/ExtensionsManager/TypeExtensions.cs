using System.Reflection;

namespace BuildingBlocks.Infrastructure.ExtensionsManager;

public static class TypeExtensions
{
    public static IEnumerable<Type> GetConcreteImplementationsOfGenericInterface(this Type? genericInterfaceTypeDefinition)
    {
        if (genericInterfaceTypeDefinition is not null)
        {
            return Assembly.GetAssembly(genericInterfaceTypeDefinition)!
                           .GetTypes()
                           .Where(type => !type.IsAbstract)
                           .Where(type => type.GetInterfaces().Any(interfaceType => interfaceType.IsConstructedFrom(genericInterfaceTypeDefinition)));
        }

        return Enumerable.Empty<Type>();
    }


    public static bool IsConstructedFrom(this Type constructedGenericInterface, Type genericInterfaceTypeDefinition)
    {
        return constructedGenericInterface.IsGenericType && constructedGenericInterface.GetGenericTypeDefinition() == genericInterfaceTypeDefinition;
    }

    public static IEnumerable<Type> GetConcreteImplementationsOf<TInterface>()
    {
        var interfaceType = typeof(TInterface);
        return Assembly.GetAssembly(interfaceType)!
                       .GetTypes()
                       .Where(type => !type.IsAbstract && interfaceType.IsAssignableFrom(type));
    }
}
