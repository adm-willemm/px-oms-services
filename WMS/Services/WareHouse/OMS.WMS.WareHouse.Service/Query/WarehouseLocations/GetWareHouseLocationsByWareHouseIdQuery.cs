namespace OMS.WMS.WareHouse.Service.Query.WarehouseLocations;

public record GetWareHouseLocationsByWareHouseIdQuery(Guid WarehouseId, int Page, int PageSize) : IRequest<OMSResponse>;