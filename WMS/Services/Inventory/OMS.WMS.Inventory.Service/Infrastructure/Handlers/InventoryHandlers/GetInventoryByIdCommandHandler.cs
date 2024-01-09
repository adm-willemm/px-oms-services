using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.InventoryHandlers;

public class GetInventoryByIdCommandHandler : IRequestHandler<GetInventoryByIdQuery, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public GetInventoryByIdCommandHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(GetInventoryByIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _inventoryService.GetInventoryByIdAsync(query.InventoryId);
        var mappedData = data?.Adapt<InventoryResponse>();
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

