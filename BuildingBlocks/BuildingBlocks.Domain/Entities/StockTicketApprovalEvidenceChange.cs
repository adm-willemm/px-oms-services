using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class StockTicketApprovalEvidenceChange
{
    public int Id { get; set; }

    public Guid StockTicketApprovalEvidenceId { get; set; }

    public int ApprovalEvidenceStatusId { get; set; }

    public string Note { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ApprovalEvidenceStatus ApprovalEvidenceStatus { get; set; } = null!;

    public virtual StockTicketApprovalEvidence StockTicketApprovalEvidence { get; set; } = null!;
}
