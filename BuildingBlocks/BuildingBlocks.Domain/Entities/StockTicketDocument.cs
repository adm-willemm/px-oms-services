using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class StockTicketDocument
{
    public Guid StockTicketId { get; set; }

    public Guid DocumentId { get; set; }

    public Guid ReferenceNo { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public virtual Document Document { get; set; } = null!;

    public virtual StockTicket StockTicket { get; set; } = null!;
}
