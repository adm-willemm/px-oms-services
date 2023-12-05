using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Query.WarehouseLocations;

public record GetWareHouseLocationsByWareHouseIdQuery(PaginationModel PaginationModel, Guid WarehouseId) : IRequest<OMSResponse>;