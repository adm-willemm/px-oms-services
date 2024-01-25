

namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record GetAllWarehousesQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, BuildingBlocks.Domain.Filters.GetWarehousesFilter filter) : IRequest<OMSResponse>;
