using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.InventoryHandlers;

public class GetTotalOfConsumablesByWarehouseIdQueryHandler : IRequestHandler<GetTotalOfConsumablesByWarehouseIdQuery, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public GetTotalOfConsumablesByWarehouseIdQueryHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(GetTotalOfConsumablesByWarehouseIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _inventoryService.GetTotalOfConsumablesByWarehouseIdAsync(query.WarehouseId);
        return OMSResponse.CustomExistsResponse(data);
    }
}

