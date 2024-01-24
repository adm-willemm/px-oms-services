using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.WarehouseLocation;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.WarehouseLocations;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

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
        var result = await _locationService.GetAllWareHouseLocations(request.pagination, request.Filter);

        return OMSResponse.CustomExistsResponse(
        new
        {
            Data = result.EntityData.Adapt<List<WarehouseLocationDto>>(),
            CurrentPage = request.pagination.Page,
            PageSize = request.pagination.PageSize,
            OrderBy = request.pagination.SortBy,
            TotalPages = (int)Math.Ceiling(result.TotalCount / (double)request.pagination.PageSize)
            });
    }
}