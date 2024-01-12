using BuildingBlocks.Domain.Models;
using OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.InventoryHandlers;

public class GetInventoriesFilterCommandHandler : IRequestHandler<GetInventoryByFiltersQuery, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public GetInventoriesFilterCommandHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(GetInventoryByFiltersQuery request, CancellationToken cancellationToken)
    {
        var response = await _inventoryService.GetInventoriesByFilterAsync(request.pagination, request.Filter, cancellationToken);
        var data = response.EntityData?.Adapt<List<InventoryResponse>>();

        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = data,
                        CurrentPage = request.pagination.Page,
                        PageSize = request.pagination.PageSize,
                        OrderBy = request.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(response.TotalCount / (double)request.pagination.PageSize)
                    });
    }
}

