using BuildingBlocks.Domain.Entities;
using OMS.WMS.Warehouse.Data.Models.Responses.Regions;
using OMS.WMS.Warehouse.Data.Models.Responses.Warehouses;

namespace OMS.WMS.Warehouse.Data.Models;

public static class DataConfigurations
{
    public static WarehouseResponse ToWarehouseResponse(this BuildingBlocks.Domain.Entities.Warehouse warehouse)
    => new()
    {
        AllowBinLocations = warehouse.AllowBinLocations,
        AllowBuyInto = warehouse.AllowBuyInto,
        AllowNegativeStock = warehouse.AllowNegativeStock,
        AllowSellFrom = warehouse.AllowSellFrom,
        CanDispatch = warehouse.CanDispatch,
        CanReceive = warehouse.CanReceive,
        CanReceivePR = warehouse.CanReceivePR,
        Code = warehouse.Code,
        CompanyId = warehouse.CompanyId,
        Description = warehouse.Description,
        GPSLocation = warehouse.GPSLocation,
        mig_wh_id = warehouse.mig_wh_id,
        Notes = warehouse.Notes,
        ParentWarehouseId = warehouse.ParentWarehouseId,
        RegionId = warehouse.RegionId,
        SageEvoTypeId = warehouse.SageEvoTypeId,
        WarehouseTypeId = warehouse.WarehouseTypeId,
        RegionResponse = warehouse?.Region?.ToRegionResponse(),
        WarehouseTypeResponse = warehouse?.WarehouseType?.ToWarehouseTypeResponse(),
        WarehouseId = warehouse.Id
    };

    public static List<WarehouseResponse> ToWarehouseListResponse(this List<BuildingBlocks.Domain.Entities.Warehouse> warehouses)
    {
        var result = new List<WarehouseResponse>();
        if (warehouses?.Count < 1)
            return result;

        result.AddRange(warehouses.Select(warehouse => new WarehouseResponse()
        {
            AllowBinLocations = warehouse.AllowBinLocations,
            AllowBuyInto = warehouse.AllowBuyInto,
            AllowNegativeStock = warehouse.AllowNegativeStock,
            AllowSellFrom = warehouse.AllowSellFrom,
            CanDispatch = warehouse.CanDispatch,
            CanReceive = warehouse.CanReceive,
            CanReceivePR = warehouse.CanReceivePR,
            Code = warehouse.Code,
            CompanyId = warehouse.CompanyId,
            Description = warehouse.Description,
            GPSLocation = warehouse.GPSLocation,
            mig_wh_id = warehouse.mig_wh_id,
            Notes = warehouse.Notes,
            ParentWarehouseId = warehouse.ParentWarehouseId,
            RegionId = warehouse.RegionId,
            SageEvoTypeId = warehouse.SageEvoTypeId,
            WarehouseTypeId = warehouse.WarehouseTypeId,
            RegionResponse = warehouse?.Region?.ToRegionResponse(),
            WarehouseTypeResponse = warehouse?.WarehouseType?.ToWarehouseTypeResponse(),
            WarehouseId = warehouse.Id
        }));
        return result;
    }

    public static RegionResponse ToRegionResponse(this Region region)
    => new()
    {
        Code = region.Code,
        CountryId = region.CountryId,
        Description = region.Description,
        Id = region.Id,
        MagisterialDistrict = region.MagisterialDistrict,
        mig_district_id = region.mig_district_id,
        mig_mag_district_id = region.mig_mag_district_id,
        PostalCode = region.PostalCode,
        ProvinceId = region.ProvinceId,
        SubDistrict = region.SubDistrict
    };

    public static WarehouseTypeResponse ToWarehouseTypeResponse(this WarehouseType warehouseType)
    => new()
    {
        Code = warehouseType.Code,
        Description = warehouseType.Description,
        Id = warehouseType.Id,
        IsOperational = warehouseType.IsOperational
    };
}