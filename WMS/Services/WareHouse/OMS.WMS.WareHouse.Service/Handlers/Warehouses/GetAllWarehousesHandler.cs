using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.Warehouses;

namespace OMS.WMS.WareHouse.Service.Handlers.Warehouses;

public class GetAllWarehousesHandler : IRequestHandler<GetAllWarehousesQuery, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;
    public GetAllWarehousesHandler(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService; 
    }

    public async Task<OMSResponse> Handle(GetAllWarehousesQuery request, CancellationToken cancellationToken)
    {
        var response = await _warehouseService.GetAllWarehouses(request.Page, request.PageSize);
        if (response?.Count() < 1)
            return OMSResponse.CustomExistsResponse(response);

        return OMSResponse.SuccessResponse(response.Adapt<IEnumerable<WarehouseDto>>());
    }
}