using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities.StockTicketEntities;

public partial class StockTicketStatusChange
{
    public int Id { get; set; }

    public Guid StockTicketId { get; set; }

    public int StockTicketStatusId { get; set; }

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual StockTicket StockTicket { get; set; } = null!;

    public virtual StockTicketStatus StockTicketStatus { get; set; } = null!;
}
