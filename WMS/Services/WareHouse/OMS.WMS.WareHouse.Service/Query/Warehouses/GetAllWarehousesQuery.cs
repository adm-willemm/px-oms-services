using OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;

namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record GetAllWarehousesQuery(int Page, int PageSize, WarehouseFilters WarehouseFilters) : IRequest<OMSResponse>;