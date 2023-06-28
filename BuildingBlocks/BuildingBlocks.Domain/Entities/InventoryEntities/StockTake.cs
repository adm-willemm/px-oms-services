using BuildingBlocks.Domain.Entities.WareHouseEntities;
using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.InventoryEntities;

public partial class StockTake
{
    public Guid Id { get; set; }

    public Guid AccountingPeriodId { get; set; }

    public Guid WarehouseId { get; set; }

    public int StockTakeStatusId { get; set; }

    public string Description { get; set; } = null!;

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual AccountingPeriod AccountingPeriod { get; set; } = null!;

    public virtual ICollection<StockTakeApproval> StockTakeApprovals { get; } = new List<StockTakeApproval>();

    public virtual ICollection<StockTakeItem> StockTakeItems { get; } = new List<StockTakeItem>();

    public virtual StockTakeStatus StockTakeStatus { get; set; } = null!;

    public virtual WareHouse Warehouse { get; set; } = null!;
}
