
namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record GetChildWarehousesByParentIdQuery(Guid parentWarehouseId) : IRequest<OMSResponse> { }
