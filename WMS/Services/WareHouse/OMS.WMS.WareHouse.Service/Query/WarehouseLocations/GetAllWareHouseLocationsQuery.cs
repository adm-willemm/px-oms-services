namespace OMS.WMS.WareHouse.Service.Query.WarehouseLocations;

public record GetAllWareHouseLocationsQuery(int Page, int PageSize) : IRequest<OMSResponse>;