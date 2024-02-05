using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class GetChildInventoriesByParentIdHandler : IRequestHandler<GetChildInventoriesByParentIdQuery, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public GetChildInventoriesByParentIdHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(GetChildInventoriesByParentIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _inventoryService.GetChildInventoriesByParentId(query.parentProductId);
        var mappedData = data?.Adapt<List<InventoryResponse>>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

