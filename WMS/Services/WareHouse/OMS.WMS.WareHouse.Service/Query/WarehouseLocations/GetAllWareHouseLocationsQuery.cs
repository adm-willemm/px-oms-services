using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Query.WarehouseLocations;

public record GetAllWareHouseLocationsQuery(PaginationModel PaginationModel) : IRequest<OMSResponse>;