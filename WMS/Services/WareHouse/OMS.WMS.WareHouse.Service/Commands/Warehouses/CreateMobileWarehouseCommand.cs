using OMS.WMS.Warehouse.Data.Models.Requests.MobileWarehouse;

namespace OMS.WMS.WareHouse.Service.Commands.Warehouses;

public record CreateMobileWarehouseCommand(CreateMobileWarehouseRequest CreateMobileWarehouseRequest) : IRequest<OMSResponse>;