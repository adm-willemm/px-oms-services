using OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.InventoryHandlers;

public class GetInventoriesByWarehouseIdCommandHandler : IRequestHandler<GetInventoriesByWarehouseIdQuery, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public GetInventoriesByWarehouseIdCommandHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(GetInventoriesByWarehouseIdQuery query, CancellationToken cancellationToken)
    {
        List<BuildingBlocks.Domain.Entities.Inventory?> data = await _inventoryService.GetInventoryByIdWarehouseId(query.WarehouseId);
        List<InventoryOutputModel>? mappedData = data?.Adapt<List<InventoryOutputModel>>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

