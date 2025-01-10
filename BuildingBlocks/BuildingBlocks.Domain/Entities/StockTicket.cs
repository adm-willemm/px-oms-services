using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class StockTicket
{
    public Guid Id { get; set; }

    public int StockTicketTypeId { get; set; }

    public int StockTicketStatusId { get; set; }

    public Guid FromWarehouseId { get; set; }

    public Guid ToWarehouseId { get; set; }

    public string? Description { get; set; }

    public string? TrackingNo { get; set; }

    public string? TicketNo { get; set; }

    public string? HashId { get; set; }

    public string? Notes { get; set; }

    public Guid? ParentId { get; set; }

    public bool IsDeleted { get; set; }

    public bool? IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual Warehouse FromWarehouse { get; set; } = null!;

    public virtual ICollection<StockTicket> InverseParent { get; } = new List<StockTicket>();

    public virtual StockTicket? Parent { get; set; }

    public virtual ICollection<StockTicketDocument> StockTicketDocuments { get; } = new List<StockTicketDocument>();

    public virtual ICollection<StockTicketItem> StockTicketItems { get; } = new List<StockTicketItem>();

    public virtual StockTicketStatus StockTicketStatus { get; set; } = null!;

    public virtual ICollection<StockTicketStatusChange> StockTicketStatusChanges { get; } = new List<StockTicketStatusChange>();

    public virtual StockTicketType StockTicketType { get; set; } = null!;

    public virtual ICollection<StockTransaction> StockTransactions { get; } = new List<StockTransaction>();

    public virtual Warehouse ToWarehouse { get; set; } = null!;

    public virtual ICollection<JobCard> JobCards { get; } = new List<JobCard>();

    public virtual ICollection<Photo> Photos { get; } = new List<Photo>();
}
