using OMS.WMS.Inventory.Service.Models.Input;
using System.Reflection;

namespace OMS.WMS.Inventory.Api.Mapping
{
    using BuildingBlocks.Domain.Entities;
    using BuildingBlocks.Domain.Models;
    using OMS.WMS.Uom.Api.Request;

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

            TypeAdapterConfig<Inventory, UpdateInventoryInputModel>
                .NewConfig()
                .Map(dest => dest.InventoryId, src => src.Id);

            TypeAdapterConfig<Inventory, InventoryStatusInputModel>
                .NewConfig()
                .Map(dest => dest.InventoryId, src => src.Id);

            TypeAdapterConfig<UpdateUomRequest, UOMDto>
                .NewConfig()
                .Map(dest => dest.Id, src => src.UomId);

            TypeAdapterConfig<CreateUomRequest, UOMDto>
                .NewConfig()
                .Map(dest => dest.IsActive, src => true);

            TypeAdapterConfig.GlobalSettings.Default.IgnoreNullValues(true);
            TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
        }
    }
}
