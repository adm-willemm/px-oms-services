using Azure;
using BuildingBlocks.Domain.Models;
using Mapster;
using OMS.WMS.Warehouse.Data.Models.Responses.Warehouses;
using OMS.WMS.WareHouse.Service.Core.Interfaces;
using OMS.WMS.WareHouse.Service.Query.Warehouses;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class GetParentWarehouseByChildIdHandler : IRequestHandler<GetParentWarehouseByChildIdQuery, OMSResponse>
{
    private readonly IWarehouseService _warehouseService;

    public GetParentWarehouseByChildIdHandler(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;
    }

    public async Task<OMSResponse> Handle(GetParentWarehouseByChildIdQuery query, CancellationToken cancellationToken)
    {
        var response = await _warehouseService.GetParentWarehouseByChildId(query.childWarehouseId);
        return OMSResponse.CustomExistsResponse(response.Adapt<WarehouseDto>());
    }
}

