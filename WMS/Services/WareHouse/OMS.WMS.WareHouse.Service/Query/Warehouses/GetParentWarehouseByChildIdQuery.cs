
namespace OMS.WMS.WareHouse.Service.Query.Warehouses;

public record GetParentWarehouseByChildIdQuery(Guid childWarehouseId) : IRequest<OMSResponse> { }
