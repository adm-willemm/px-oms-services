using OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;

namespace OMS.WMS.WareHouse.Service.Commands.Warehouses;

public record UpdateWarehouseCommand(UpdateWarehouseRequest UpdateWarehouseRequest, Guid CompanyId, Guid WarehouseId) : IRequest<OMSResponse>;