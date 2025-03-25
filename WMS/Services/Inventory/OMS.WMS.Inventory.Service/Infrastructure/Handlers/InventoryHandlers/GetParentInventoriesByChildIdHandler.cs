using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class GetParentInventoriesByChildIdHandler : IRequestHandler<GetParentInventoriesByChildIdQuery, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public GetParentInventoriesByChildIdHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(GetParentInventoriesByChildIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _inventoryService.GetParentInventoriesByChildId(query.childProductId);
        var mappedData = data?.Adapt<List<InventoryResponse>>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

