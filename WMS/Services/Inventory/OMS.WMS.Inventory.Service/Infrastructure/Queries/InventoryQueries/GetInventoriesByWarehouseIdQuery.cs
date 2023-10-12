namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;

public record GetInventoriesByWarehouseIdQuery : IRequest<OMSResponse>
{
    public Guid WarehouseId { get; set; }

    public GetInventoriesByWarehouseIdQuery(Guid warehouseId)
    {
        WarehouseId = warehouseId;
    }
}
