
using AutoMapper;
using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Entities.WareHouseEntities;
using BuildingBlocks.Domain.Models.Request.UtilitiesRequests.Barcode;

namespace OMS.WMS.Warehouse.Api;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
        CreateMap<WarehouseType, WarehouseTypeDto>();
        CreateMap<WareHouse, WarehouseDto>();
        CreateMap<WarehouseBarcode, WarehouseBarcodeDto>();
        CreateMap<WarehouseCertificate, WarehouseCertificateDto>();
        CreateMap<WarehouseLocation, WarehouseLocationDto>();
        CreateMap<WarehouseLocationBarcode, WarehouseLocationBarcodeDto>();
        CreateMap<WarehouseNotification, WarehouseNotificationDto>();
    }
}
