using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.WarehouseLocation;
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
        var result = await _locationService.GetAllWareHouseLocations(request.PaginationModel);
        return OMSResponse.CustomExistsResponse(new WarehouseLocationListResponse
        {
            WarehouseLocations = result.EntityData?.Adapt<List<WarehouseLocationDto>>(),
            CurrentPage = request.PaginationModel.Page,
            PageSize = request.PaginationModel.PageSize,
            TotalPages = (int)Math.Ceiling(result.TotalCount / (double)request.PaginationModel.PageSize)
        });
    }
}