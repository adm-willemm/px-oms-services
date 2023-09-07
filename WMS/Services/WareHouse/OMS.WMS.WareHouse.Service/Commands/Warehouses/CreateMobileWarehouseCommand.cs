using OMS.WMS.Warehouse.Data.Requests.Warehouses;

namespace OMS.WMS.WareHouse.Service.Commands.Warehouses;

public record CreateMobileWarehouseCommand(CreateMobileWarehouseRequest CreateMobileWarehouseRequest, Guid WarehouseId, Guid CompanyId) : IRequest<OMSResponse>;