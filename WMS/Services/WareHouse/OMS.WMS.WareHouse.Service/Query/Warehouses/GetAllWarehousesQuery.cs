namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record GetAllWarehousesQuery(int Page, int PageSize) : IRequest<OMSResponse>;