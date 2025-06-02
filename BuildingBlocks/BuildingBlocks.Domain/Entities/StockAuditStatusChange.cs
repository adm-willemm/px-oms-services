using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class StockAuditStatusChange
{
    public int Id { get; set; }

    public Guid StockAuditId { get; set; }

    public int StockAuditStatusId { get; set; }

    public string? Note { get; set; }

    public Guid? AssignedToId { get; set; }

    public string? GPSCoOrdinates { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Person? AssignedTo { get; set; }

    public virtual StockAudit StockAudit { get; set; } = null!;

    public virtual StockAuditStatus StockAuditStatus { get; set; } = null!;
}
