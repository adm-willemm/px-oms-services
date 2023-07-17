using BuildingBlocks.Domain;
using BuildingBlocks.Infrastructure.MappingManager;
using Mapster;
using Microsoft.Extensions.DependencyInjection;

namespace BuildingBlocks.Infrastructure.MappingManager
{
    public static class MapsterConfiguration
    {
        public static TypeAdapterConfig AddMapster(this IServiceCollection services, int? maxDepth = 3, bool withPreserve = false)
        {
            TypeAdapterConfig.GlobalSettings.Default.PreserveReference(withPreserve);
            Mapster.TypeAdapterConfig.GlobalSettings.Scan(typeof(BaseORMType<,>).Assembly);
            Mapster.TypeAdapterConfig.GlobalSettings.Default.MaxDepth(maxDepth);
            //, params Type[] preservedTypes
            //if (preservedTypes != null)
            //{
            //    foreach (var type in preservedTypes)
            //    {
            //        var genericArguments = type.BaseType.GetGenericArguments();
            //        TypeAdapterConfig.GlobalSettings.ForType(genericArguments[1], genericArguments[0]).PreserveReference(true);
            //    }
            //}

            return TypeAdapterConfig.GlobalSettings;
        }
        public static TypeAdapterConfig PreserveReference<TDto, TModel>(this TypeAdapterConfig config)
        {
            TypeAdapterConfig<TDto, TModel>.NewConfig().PreserveReference(true);

            var genericArguments = typeof(TDto)?.BaseType?.GetGenericArguments();

            if (genericArguments == null)
            {
                throw new InvalidCastException($"Cannot map specified type: {typeof(TDto).Name}");
            }

            TypeAdapterConfig.GlobalSettings.ForType(genericArguments[1], genericArguments[0]).PreserveReference(true);

            return config;
        }
    }
}
