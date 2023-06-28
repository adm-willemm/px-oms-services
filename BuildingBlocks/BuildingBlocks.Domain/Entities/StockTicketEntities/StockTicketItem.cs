using BuildingBlocks.Domain.Entities.InventoryEntities;

namespace BuildingBlocks.Domain.Entities.StockTicketEntities;

public partial class StockTicketItem
{
    public Guid Id { get; set; }

    public Guid StockTicketId { get; set; }

    public int StockTicketItemStatusId { get; set; }

    public Guid? InventoryId { get; set; }

    public int Quantity { get; set; }

    public string Notes { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Inventory? Inventory { get; set; }

    public virtual StockTicket StockTicket { get; set; } = null!;

    public virtual StockTicketItemStatus StockTicketItemStatus { get; set; } = null!;
}
