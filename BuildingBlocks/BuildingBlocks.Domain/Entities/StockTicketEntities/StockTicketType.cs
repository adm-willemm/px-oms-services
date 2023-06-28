using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.StockTicketEntities;

public partial class StockTicketType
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

    public virtual ICollection<StockTicketApprovalHeader> StockTicketApprovalHeaders { get; } = new List<StockTicketApprovalHeader>();

    public virtual ICollection<StockTicketStatus> StockTicketStatuses { get; } = new List<StockTicketStatus>();

    public virtual ICollection<StockTicketWorkflow> StockTicketWorkflows { get; } = new List<StockTicketWorkflow>();

    public virtual ICollection<StockTicket> StockTickets { get; } = new List<StockTicket>();
}
