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

    public async Task<OMSResponse> Handle(GetInventoryByFiltersQuery query, CancellationToken cancellationToken)
    {
        var inventoryPaginatedData = new InventoryOutputPaginatedData(); 
        var data = await _inventoryService.GetInventoriesByFilterAsync(query.InventoryFiltersInput);
        var mappedData = data.EntityData.Adapt(inventoryPaginatedData.InventoryData);

        InventoryOutputPaginatedData pagedData = new()
        {
            TotalInventories = data.TotalCount,
            InventoryData = mappedData
        };

        var details = PagedList<InventoryOutputModel>.Create(mappedData!, query.InventoryFiltersInput.PageNumber, query.InventoryFiltersInput.PageSize, pagedData.TotalInventories);


        if (details.IsNull())
        {
            return OMSResponse.CustomExistsResponse(details);
        }

        pagedData.TotalPages = details.TotalPages;
        pagedData.TotalInventories = details.TotalCount;
        pagedData.CurrentPage = details.CurrentPage;
        pagedData.PageSize = details.PageSize;

        pagedData.InventoryData!.SortByProperty(c => c.Created, sortBy: query.InventoryFiltersInput.SortBy);
        return OMSResponse.CustomExistsResponse(pagedData);
    }
}

