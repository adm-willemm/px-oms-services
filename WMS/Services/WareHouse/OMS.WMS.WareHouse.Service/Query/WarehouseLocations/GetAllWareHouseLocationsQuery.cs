using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Query.WarehouseLocations;
public record GetAllWareHouseLocationsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, BuildingBlocks.Domain.Filters.GetWarehouseLocationsFilter Filter) : IRequest<OMSResponse>;