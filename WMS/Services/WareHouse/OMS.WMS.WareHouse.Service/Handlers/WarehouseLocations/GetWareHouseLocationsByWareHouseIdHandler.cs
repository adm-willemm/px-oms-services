using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.WarehouseLocation;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.WarehouseLocations;

namespace OMS.WMS.WareHouse.Service.Handlers.WarehouseLocations;

public class GetWareHouseLocationsByWareHouseIdHandler : IRequestHandler<GetWareHouseLocationsByWareHouseIdQuery, OMSResponse>
{
    private readonly IWarehouseLocationService _locationService;
    public GetWareHouseLocationsByWareHouseIdHandler(IWarehouseLocationService warehouseLocationService)
    {
        _locationService = warehouseLocationService; 
    }

    public async Task<OMSResponse> Handle(GetWareHouseLocationsByWareHouseIdQuery request, CancellationToken cancellationToken)
    {
        var result = await _locationService.GetWarehouseLocationByWarehouseId(request.PaginationModel, request.WarehouseId);
        return OMSResponse.CustomExistsResponse(
       new
       {
           Data = result.EntityData.Adapt<List<WarehouseLocationDto>>(),
           CurrentPage = request.PaginationModel.Page,
           PageSize = request.PaginationModel.PageSize,
           OrderBy = request.PaginationModel.SortBy,
           TotalPages = (int)Math.Ceiling(result.TotalCount / (double)request.PaginationModel.PageSize)
       });
    }
}