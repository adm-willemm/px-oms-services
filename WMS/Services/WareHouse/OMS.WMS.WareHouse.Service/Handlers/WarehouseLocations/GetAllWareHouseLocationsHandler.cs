using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.WarehouseLocations;

namespace OMS.WMS.WareHouse.Service.Handlers.WarehouseLocations;

public class GetAllWareHouseLocationsHandler : IRequestHandler<GetAllWareHouseLocationsQuery, OMSResponse>
{
    private readonly IWarehouseLocationService _locationService;
    public GetAllWareHouseLocationsHandler(IWarehouseLocationService warehouseLocationService)
    {
        _locationService = warehouseLocationService;
    }

    public async Task<OMSResponse> Handle(GetAllWareHouseLocationsQuery request, CancellationToken cancellationToken)
    {
        var result = await _locationService.GetAllWareHouseLocations(request.Page, request.PageSize);
        if (result?.Count() < 1)
            return OMSResponse.CustomExistsResponse(result);
        return OMSResponse.SuccessResponse(result?.Adapt<WarehouseLocationDto>());
    }
}