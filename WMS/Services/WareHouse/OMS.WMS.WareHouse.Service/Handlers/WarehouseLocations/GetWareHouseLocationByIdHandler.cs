using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.WarehouseLocation;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.WarehouseLocations;

namespace OMS.WMS.WareHouse.Service.Handlers.WarehouseLocations;

public class GetWareHouseLocationByIdHandler : IRequestHandler<GetWareHouseLocationByIdQuery, OMSResponse>
{
    private readonly IWarehouseLocationService _locationService;
    public GetWareHouseLocationByIdHandler(IWarehouseLocationService warehouseLocationService)
    {
        _locationService = warehouseLocationService; 
    }

    public async Task<OMSResponse> Handle(GetWareHouseLocationByIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _locationService.GetWareHouseLocationById(request.WarehouseLocationId);
        return OMSResponse.CustomExistsResponse(result.Adapt<WarehouseLocationDto>());
    }
}