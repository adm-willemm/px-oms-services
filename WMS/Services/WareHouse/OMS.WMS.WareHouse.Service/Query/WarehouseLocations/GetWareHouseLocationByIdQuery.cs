using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Query.WarehouseLocations;

public record GetWareHouseLocationByIdQuery(Guid WarehouseLocationId) : IRequest<OMSResponse>;