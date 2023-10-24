using BuildingBlocks.Domain.Models;

namespace OMS.WMS.WareHouse.Service.Commands.Warehouses;

public record UpdateMobileWarehouseCommand(MobileWarehouseDto MobileWarehouseDto) : IRequest<OMSResponse>;