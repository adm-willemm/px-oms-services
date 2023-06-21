
using AutoMapper;

namespace OMS.WMS.Warehouse.Api;

public class MappingProfile : Profile
{
	public MappingProfile()
	{
        CreateMap<Models.Entities.WarehouseType, Models.WarehouseTypeDto>();
        CreateMap<Models.Entities.Warehouse, Models.WarehouseDto>();
        CreateMap<Models.Entities.WarehouseBarcode, Models.WarehouseBarcodeDto>();
        CreateMap<Models.Entities.WarehouseCertificate, Models.WarehouseCertificateDto>();
        CreateMap<Models.Entities.WarehouseLocation, Models.WarehouseLocationDto>();
        CreateMap<Models.Entities.WarehouseLocationBarcode, Models.WarehouseLocationBarcodeDto>();
        CreateMap<Models.Entities.WarehouseNotification, Models.WarehouseNotificationDto>();
    }
}
