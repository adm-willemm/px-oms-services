using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.Warehouses;

public record CreateWarehouseCommand(WarehouseDto WarehouseDto) : IRequest<OMSResponse>;