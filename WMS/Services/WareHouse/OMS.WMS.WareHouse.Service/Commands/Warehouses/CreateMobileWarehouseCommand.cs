using OMS.WMS.Warehouse.Data.Models.Requests.Warehouses;

namespace OMS.WMS.WareHouse.Service.Commands.Warehouses;

public record CreateMobileWarehouseCommand(CreateMobileWarehouseRequest CreateMobileWarehouseRequest) : IRequest<OMSResponse>;