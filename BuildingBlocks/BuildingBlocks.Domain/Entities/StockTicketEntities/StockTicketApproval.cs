using BuildingBlocks.Domain.Entities.ApprovalEntities;
using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.StockTicketEntities;

public partial class StockTicketApproval
{
    public Guid ApprovalHeaderId { get; set; }

    public Guid ApprovalEvidenceId { get; set; }

    public Guid StockTicketId { get; set; }

    public virtual ApprovalEvidence ApprovalEvidence { get; set; } = null!;

    public virtual StockTicketApprovalHeader ApprovalHeader { get; set; } = null!;

    public virtual StockTicket StockTicket { get; set; } = null!;
}
