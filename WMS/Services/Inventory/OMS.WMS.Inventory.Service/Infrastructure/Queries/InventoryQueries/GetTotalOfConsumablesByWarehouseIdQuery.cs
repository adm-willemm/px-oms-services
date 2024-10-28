namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;

public record GetTotalOfConsumablesByWarehouseIdQuery : IRequest<OMSResponse>
{
    public Guid WarehouseId { get; set; }

    public GetTotalOfConsumablesByWarehouseIdQuery(Guid warehouseId)
    {
        WarehouseId = warehouseId;
    }
}
