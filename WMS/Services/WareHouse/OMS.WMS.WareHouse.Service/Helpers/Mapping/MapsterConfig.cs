using BuildingBlocks.Domain.Models;
using Mapster;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using System.Reflection;

namespace OMS.WMS.WareHouse.Service.Helpers.Mappings;

public static class MapsterConfig
{
    public static void AddMapster(this IServiceCollection services)
    {
        TypeAdapterConfig<string, List<WarehouseTypeDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<WarehouseTypeDto>>(str));
        TypeAdapterConfig<string, WarehouseTypeDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<WarehouseTypeDto>(str));
        TypeAdapterConfig<string, List<CourierDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<CourierDto>>(str));
        TypeAdapterConfig<string, CourierDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<CourierDto>(str));
        TypeAdapterConfig<string, List<CourierDriverDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<CourierDriverDto>>(str));
        TypeAdapterConfig<string, CourierDriverDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<CourierDriverDto>(str));
        TypeAdapterConfig<string, List<DeviceDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<DeviceDto>>(str));
        TypeAdapterConfig<string, DeviceDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<DeviceDto>(str));
        TypeAdapterConfig<string, List<VehicleTypeDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<VehicleTypeDto>>(str));
        TypeAdapterConfig<string, VehicleTypeDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<VehicleTypeDto>(str));
        TypeAdapterConfig<string, List<WarehouseLocationDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<WarehouseLocationDto>>(str));
        TypeAdapterConfig<string, WarehouseLocationDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<WarehouseLocationDto>(str));
        TypeAdapterConfig<string, List<WarehouseDto>>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<List<WarehouseDto>>(str));
        TypeAdapterConfig<string, WarehouseDto>.NewConfig().MapWith(str => JsonConvert.DeserializeObject<WarehouseDto>(str));       

        TypeAdapterConfig.GlobalSettings.Default.IgnoreNullValues(true);
        TypeAdapterConfig.GlobalSettings.EnableJsonMapping();
        TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
    }
}