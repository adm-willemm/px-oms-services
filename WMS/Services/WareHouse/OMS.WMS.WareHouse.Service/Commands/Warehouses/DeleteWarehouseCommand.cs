namespace OMS.WMS.WareHouse.Service.Commands.Warehouses;

public record DeleteWarehouseCommand(Guid WarehouseId, Guid CompanyId) : IRequest<OMSResponse>;