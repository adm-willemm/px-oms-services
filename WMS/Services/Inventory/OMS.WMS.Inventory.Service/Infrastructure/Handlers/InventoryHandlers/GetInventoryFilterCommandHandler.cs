using OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.InventoryHandlers;

public class GetInventoryFilterCommandHandler : IRequestHandler<GetInventoryByFiltersQuery, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public GetInventoryFilterCommandHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(GetInventoryByFiltersQuery query, CancellationToken cancellationToken)
    {
        var inventoryPaginatedData = new InventoryOutputPaginatedData();
        var data = await _inventoryService.GetInventoryByFilterAsync(query.InventoryFiltersInput);
        var mappedData = data.Adapt(inventoryPaginatedData.InventoryData);
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

