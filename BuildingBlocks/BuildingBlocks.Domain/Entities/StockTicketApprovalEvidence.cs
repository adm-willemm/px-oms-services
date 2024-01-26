using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class StockTicketApprovalEvidence
{
    public Guid Id { get; set; }

    public Guid StockTicketApprovalHeaderId { get; set; }

    public string ActionRequestUrl { get; set; } = null!;

    public Guid PersonId { get; set; }

    public Guid WarehouseId { get; set; }

    public string Note { get; set; } = null!;

    public int ApprovalEvidenceStatusId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ApprovalEvidenceStatus ApprovalEvidenceStatus { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;

    public virtual ICollection<StockTicketApprovalEvidenceChange> StockTicketApprovalEvidenceChanges { get; } = new List<StockTicketApprovalEvidenceChange>();

    public virtual StockTicketApprovalHeader StockTicketApprovalHeader { get; set; } = null!;

    public virtual Warehouse Warehouse { get; set; } = null!;
}
