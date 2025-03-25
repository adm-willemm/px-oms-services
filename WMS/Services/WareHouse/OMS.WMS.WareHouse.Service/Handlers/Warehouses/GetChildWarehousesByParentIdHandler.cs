using Azure;
using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.Warehouses;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class GetChildWarehousesByParentIdHandler : IRequestHandler<GetChildWarehousesByParentIdQuery, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;

    public GetChildWarehousesByParentIdHandler(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    public async Task<OMSResponse> Handle(GetChildWarehousesByParentIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _warehouseService.GetChildWarehousesByParentId(query.parentWarehouseId);
        return OMSResponse.CustomExistsResponse(new WarehouseListResponse
        {
            Warehouses = response.Adapt<List<WarehouseDto>>()
        });
    }
}

