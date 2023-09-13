using OMS.WMS.Warehouse.Data.Requests.WarehouseLocations;

namespace OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;

public record UpdateWarehouseLocationCommand(UpdateWarehouseLocationRequest UpdateWarehouseLocationRequest, Guid WarehouseLocationId, Guid WarehouseId) : IRequest<OMSResponse>;