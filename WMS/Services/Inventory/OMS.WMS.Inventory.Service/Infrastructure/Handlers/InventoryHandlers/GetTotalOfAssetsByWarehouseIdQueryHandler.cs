using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.InventoryHandlers;

public class GetTotalOfAssetsByWarehouseIdQueryHandler : IRequestHandler<GetTotalOfAssetsByWarehouseIdQuery, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public GetTotalOfAssetsByWarehouseIdQueryHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(GetTotalOfAssetsByWarehouseIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _inventoryService.GetTotalOfAssetsByWarehouseIdAsync(query.WarehouseId);
        return OMSResponse.CustomExistsResponse(data);
    }
}

