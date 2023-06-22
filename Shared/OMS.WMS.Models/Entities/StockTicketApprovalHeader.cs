using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class StockTicketApprovalHeader
{
    public Guid ApprovalHeaderId { get; set; }

    public int StockTicketTypeId { get; set; }

    public virtual ApprovalHeader ApprovalHeader { get; set; } = null!;

    public virtual ICollection<StockTicketApproval> StockTicketApprovals { get; } = new List<StockTicketApproval>();

    public virtual StockTicketType StockTicketType { get; set; } = null!;
}
