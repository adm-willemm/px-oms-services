using BuildingBlocks.Domain.Entities;
using OMS.WMS.Inventory.Service.Models.Input;
using System.Reflection;

namespace OMS.WMS.Inventory.Api.Mapping
{
    public static class MapsterConfig
    {
        public static void RegisterMapsterConfiguration(this IServiceCollection services)
        {
            TypeAdapterConfig<Product, UpdateProductInputModel>
                .NewConfig()
                .Map(dest => dest.ProductId, src => src.Id);

            TypeAdapterConfig<Product, ProductStatusInputModel>
                .NewConfig()
                .Map(dest => dest.ProductId, src => src.Id);

            TypeAdapterConfig.GlobalSettings.Default.IgnoreNullValues(true);
            TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
        }
    }
}
