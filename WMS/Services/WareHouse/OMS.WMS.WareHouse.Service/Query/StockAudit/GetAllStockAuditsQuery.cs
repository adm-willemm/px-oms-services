

namespace OMS.WMS.WareHouse.Service.Query.StockAudits;

public record GetAllStockAuditsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, BuildingBlocks.Domain.Filters.GetStockAuditsFilter filter) : IRequest<OMSResponse>;
