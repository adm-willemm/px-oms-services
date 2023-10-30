using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;

public record GetInventoryByFiltersQuery : IRequest<OMSResponse>
{
    public InventoryFiltersInputModel InventoryFiltersInput { get; }
    public GetInventoryByFiltersQuery(InventoryFiltersInputModel model)
    {
        InventoryFiltersInput = model;
    }
}
