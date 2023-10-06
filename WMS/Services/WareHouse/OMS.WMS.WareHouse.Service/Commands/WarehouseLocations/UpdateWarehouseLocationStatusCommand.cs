using OMS.WMS.Warehouse.Data.Models.Requests.WarehouseLocations;

namespace OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;

public record UpdateWarehouseLocationStatusCommand(UpdateWarehouseLocationStatusRequest UpdateWarehouseLocationStatusRequest, Guid WarehouseLocationId, Guid WareHouseId) : IRequest<OMSResponse>;