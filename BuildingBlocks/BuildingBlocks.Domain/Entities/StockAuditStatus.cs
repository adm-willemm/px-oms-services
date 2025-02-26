using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class StockAuditStatus
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string? Description { get; set; }

    public int? SortId { get; set; }

    public bool IsActive { get; set; }

    public Guid? ModifiedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public virtual ICollection<StockAuditStatusChange> StockAuditStatusChanges { get; } = new List<StockAuditStatusChange>();

    public virtual ICollection<StockAudit> StockAudits { get; } = new List<StockAudit>();
}
