using BuildingBlocks.Domain.Entities.StockTicketEntities;
using BuildingBlocks.Domain.Entities.WareHouseEntities;

namespace BuildingBlocks.Domain.Entities.InventoryEntities;

public partial class StockTransaction
{
    public Guid Id { get; set; }

    public Guid StockTicketId { get; set; }

    public Guid WareHouseId { get; set; }

    public int Quantity { get; set; }

    public int Movement { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual StockTicket StockTicket { get; set; } = null!;

    public virtual WareHouse WareHouse { get; set; } = null!;
}
