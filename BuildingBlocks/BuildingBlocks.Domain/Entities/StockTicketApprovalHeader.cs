using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class StockTicketApprovalHeader
{
    public Guid StockTicketApprovalHeaderId { get; set; }

    public Guid ApprovalId { get; set; }

    public Guid StockTicketId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Approval Approval { get; set; } = null!;

    public virtual ICollection<StockTicketApprovalEvidence> StockTicketApprovalEvidences { get; } = new List<StockTicketApprovalEvidence>();
}
