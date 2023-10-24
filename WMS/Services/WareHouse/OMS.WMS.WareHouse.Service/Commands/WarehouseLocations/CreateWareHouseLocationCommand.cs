using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;

public record CreateWareHouseLocationCommand(WarehouseLocationDto WarehouseLocationDto) : IRequest<OMSResponse>;