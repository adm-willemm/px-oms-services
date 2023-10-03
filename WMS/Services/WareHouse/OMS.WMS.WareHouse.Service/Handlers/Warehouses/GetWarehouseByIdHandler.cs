using OMS.WMS.Warehouse.Data.Models;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.Warehouses;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class GetWarehouseByIdHandler : IRequestHandler<GetWarehouseByIdQuery, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;
    public GetWarehouseByIdHandler(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;  
    }

    public async Task<OMSResponse> Handle(GetWarehouseByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _warehouseService.GetWarehouseById(request.WarehouseId);
        if (result is null)
            return OMSResponse.CustomExistsResponse(result);
        return OMSResponse.SuccessResponse(result.ToWarehouseResponse());
    }
}
