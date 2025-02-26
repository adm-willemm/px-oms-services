using OMS.WMS.Inventory.Service.Models.Input;
using System.Reflection;

namespace OMS.WMS.Inventory.Api.Mapping
{
    using BuildingBlocks.Domain.Entities;
    using BuildingBlocks.Domain.Models;
    using OMS.WMS.Inventory.Api.Models;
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

            TypeAdapterConfig<Inventory, InventoryDto>
                .NewConfig()
                .PreserveReference(true);

            TypeAdapterConfig<Warehouse, WarehouseDto>
                .NewConfig()
                .PreserveReference(true);

            TypeAdapterConfig<WarehouseLocation, WarehouseLocationDto>
                .NewConfig()
                .PreserveReference(true);

            TypeAdapterConfig<Product, ProductDto>
                .NewConfig()
                .PreserveReference(true);

            TypeAdapterConfig<ProductDto, WinsProdListResponseModel>
                .NewConfig()
                .Map(dest => dest.Active, src => src.IsActive)
                .Map(dest => dest.Code, src => src.ExternalCode)
                .Map(dest => dest.Description, src => src.Description);

            TypeAdapterConfig<UOM, UOMDto>
                .NewConfig()
                .PreserveReference(true);

            TypeAdapterConfig<InventoryStatus, InventoryStatusDto>
                .NewConfig()
                .PreserveReference(true);

            TypeAdapterConfig<Order, OrderDto>
                .NewConfig()
                .PreserveReference(true);

            TypeAdapterConfig<OrderItem, OrderItemDto>
                .NewConfig()
                .PreserveReference(true);

            TypeAdapterConfig<OrderStatusDto, OrderStatus>
                .NewConfig()
                .PreserveReference(true);


            TypeAdapterConfig.GlobalSettings.Default.IgnoreNullValues(true);
            TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
        }
    }
}
