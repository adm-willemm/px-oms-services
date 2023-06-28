using BuildingBlocks.Domain.Entities.InventoryEntities;

namespace BuildingBlocks.Domain.Entities;

public partial class StockTakeItem
{
    public Guid Id { get; set; }

    public Guid StockTakeId { get; set; }

    public Guid InventoryId { get; set; }

    public Guid StockLocationId { get; set; }

    public int StockTakeItemStatusId { get; set; }

    public int QtyCounted { get; set; }

    public int ExpectedQty { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Inventory Inventory { get; set; } = null!;

    public virtual StockTake StockTake { get; set; } = null!;

    public virtual StockTakeItemStatus StockTakeItemStatus { get; set; } = null!;
}
