using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.Warehouses;

public record CreateMobileWarehouseCommand(MobileWarehouseDto MobileWarehouseDto) : IRequest<OMSResponse>;