namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record GetManagerByWarehouseIdQuery(Guid WarehouseId) : IRequest<OMSResponse>;