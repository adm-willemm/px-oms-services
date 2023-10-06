namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;

public record GetInventoryByIdQuery : IRequest<OMSResponse>
{
    public Guid InventoryId { get; set; }

    public GetInventoryByIdQuery(Guid inventoryId)
    {
        InventoryId = inventoryId;
    }
}
