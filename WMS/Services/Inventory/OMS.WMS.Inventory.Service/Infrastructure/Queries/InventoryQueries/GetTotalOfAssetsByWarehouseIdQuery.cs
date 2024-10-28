namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;

public record GetTotalOfAssetsByWarehouseIdQuery : IRequest<OMSResponse>
{
    public Guid WarehouseId { get; set; }

    public GetTotalOfAssetsByWarehouseIdQuery(Guid warehouseId)
    {
        WarehouseId = warehouseId;
    }
}
