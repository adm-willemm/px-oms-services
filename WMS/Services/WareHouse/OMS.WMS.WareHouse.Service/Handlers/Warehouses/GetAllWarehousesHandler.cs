using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.Warehouses;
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

    public async Task<OMSResponse> Handle(GetAllWarehousesQuery query, CancellationToken token)
    {
        var response = await _warehouseService.GetAllWarehouses(query.pagination, query.filter);
        return OMSResponse.CustomExistsResponse(new WarehouseListResponse
        {
            Warehouses = response.EntityData?.Adapt<List<WarehouseDto>>(),
            CurrentPage = query.pagination.Page,
            PageSize = query.pagination.PageSize,
            TotalPages = (int)Math.Ceiling(response.TotalCount / (double)query.pagination.PageSize)
        });
    }
}