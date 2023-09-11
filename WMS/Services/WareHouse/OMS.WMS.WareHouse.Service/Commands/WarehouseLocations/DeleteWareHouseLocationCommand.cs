namespace OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;

public record DeleteWareHouseLocationCommand(Guid WarehouseLocationId, Guid WareHouseId) : IRequest<OMSResponse>;