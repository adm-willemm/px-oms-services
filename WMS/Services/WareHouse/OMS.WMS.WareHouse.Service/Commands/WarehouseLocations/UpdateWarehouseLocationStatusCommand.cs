using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;

public record UpdateWarehouseLocationStatusCommand(WarehouseLocationDto WarehouseLocationDto) : IRequest<OMSResponse>;