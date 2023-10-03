using OMS.WMS.Warehouse.Data.Models.Requests.WarehouseLocations;

namespace OMS.WMS.WareHouse.Service.Commands.WarehouseLocations;

public record CreateWareHouseLocationCommand(CreateWarehouseLocationRequest CreateWarehouseLocationRequest, Guid WarehouseId) : IRequest<OMSResponse>;