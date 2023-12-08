

namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record GetAllWarehousesQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, BuildingBlocks.Domain.Models.BaseFilter filter) : IRequest<OMSResponse>;
