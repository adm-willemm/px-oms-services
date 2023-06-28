using BuildingBlocks.Domain.Entities.InventoryEntities;

namespace BuildingBlocks.Domain.Entities;

public partial class StockAdjustmentItem
{
    public Guid Id { get; set; }

    public Guid StockAdjustmentHeaderId { get; set; }

    public Guid InventoryId { get; set; }

    public int Quantity { get; set; }

    public int Movement { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Inventory Inventory { get; set; } = null!;

    public virtual StockAdjustmentHeader StockAdjustmentHeader { get; set; } = null!;
}
