using OMS.WMS.Warehouse.Data.Requests.Warehouses;

namespace OMS.WMS.WareHouse.Service.Commands.Warehouses;

public record UpdateWarehouseStatusCommand(UpdateWarehouseStatusRequest UpdateWarehouseStatusRequest, Guid WarehouseId, Guid CompanyId) : IRequest<OMSResponse>;