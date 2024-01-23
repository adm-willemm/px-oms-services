using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class ApprovalEvidenceStatus
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CompanyApprovalEvidenceStatusChange> CompanyApprovalEvidenceStatusChanges { get; } = new List<CompanyApprovalEvidenceStatusChange>();

    public virtual ICollection<CompanyApprovalEvidence> CompanyApprovalEvidences { get; } = new List<CompanyApprovalEvidence>();

    public virtual ICollection<StockTicketApprovalEvidenceChange> StockTicketApprovalEvidenceChanges { get; } = new List<StockTicketApprovalEvidenceChange>();

    public virtual ICollection<StockTicketApprovalEvidence> StockTicketApprovalEvidences { get; } = new List<StockTicketApprovalEvidence>();
}
