using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class StockAdjustmentHeader
{
    public Guid Id { get; set; }

    public Guid WarehouseId { get; set; }

    public int StockAdjustmentReasonId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<StockAdjustmentItem> StockAdjustmentItems { get; } = new List<StockAdjustmentItem>();

    public virtual StockAdjustmentReason StockAdjustmentReason { get; set; } = null!;
}
