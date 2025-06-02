using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class StockAudit
{
    public Guid Id { get; set; }

    public int StockAuditStatusId { get; set; }

    public int StockAuditTypeId { get; set; }

    public string? RetailerId { get; set; }

    public Guid? WarehouseId { get; set; }

    public Guid? CRMTeamId { get; set; }

    public Guid? AssignedToId { get; set; }

    public string? Notes { get; set; }

    public Guid? ModifiedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public virtual Person? AssignedTo { get; set; }

    public virtual CRMTeam? CRMTeam { get; set; }

    public virtual ICollection<StockAuditItem> StockAuditItems { get; } = new List<StockAuditItem>();

    public virtual StockAuditStatus StockAuditStatus { get; set; } = null!;

    public virtual ICollection<StockAuditStatusChange> StockAuditStatusChanges { get; } = new List<StockAuditStatusChange>();

    public virtual StockAuditType StockAuditType { get; set; } = null!;

    public virtual Warehouse? Warehouse { get; set; }
}
