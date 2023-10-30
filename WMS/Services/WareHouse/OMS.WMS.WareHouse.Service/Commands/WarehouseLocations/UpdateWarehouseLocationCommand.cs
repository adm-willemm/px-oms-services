using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;

public record UpdateWarehouseLocationCommand(WarehouseLocationDto WarehouseLocationDto) : IRequest<OMSResponse>;