using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class StockTicketItem
{
    public Guid Id { get; set; }

    public Guid StockTicketId { get; set; }

    public int? StockTicketItemStatusId { get; set; }

    public Guid InventoryId { get; set; }

    public string? SerialNumber { get; set; }

    public string? Barcode { get; set; }

    public int Quantity { get; set; }

    public string? Notes { get; set; }

    public bool IsDeleted { get; set; }

    public bool? IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Inventory Inventory { get; set; } = null!;

    public virtual StockTicket StockTicket { get; set; } = null!;

    public virtual StockTicketItemStatus? StockTicketItemStatus { get; set; }
}
