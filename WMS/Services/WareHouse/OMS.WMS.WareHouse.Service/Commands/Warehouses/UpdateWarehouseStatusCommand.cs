using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.Warehouses;

public record UpdateWarehouseStatusCommand(WarehouseDto WarehouseDto) : IRequest<OMSResponse>;