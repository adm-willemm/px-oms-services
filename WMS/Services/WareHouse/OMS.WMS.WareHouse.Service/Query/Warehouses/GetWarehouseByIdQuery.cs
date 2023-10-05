namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record GetWarehouseByIdQuery(Guid WarehouseId) : IRequest<OMSResponse>;