using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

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

    public virtual ICollection<ApprovalEvidenceStatusChange> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChange>();

    public virtual ICollection<ApprovalEvidence> ApprovalEvidences { get; } = new List<ApprovalEvidence>();
}
