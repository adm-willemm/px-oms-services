using System.Text.Json.Serialization;

namespace BuildingBlocks.Domain.Entities;

public partial class StockTicket
{
    public Guid Id { get; set; }

    public int StockTicketTypeId { get; set; }

    public int StockTicketStatusId { get; set; }

    public string Description { get; set; } = null!;

    public string TrackingNo { get; set; } = null!;

    public string TicketNo { get; set; } = null!;

    public string HashId { get; set; } = null!;

    public Guid FromWarehouseId { get; set; }

    public Guid ToWarehouseId { get; set; }

    public string Notes { get; set; } = null!;

    public Guid? ParentId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
    
    public virtual Warehouse FromWarehouse { get; set; } = null!;
 
    public virtual ICollection<StockTicketApproval> StockTicketApprovals { get; set; } = new List<StockTicketApproval>();

    public virtual ICollection<StockTicketItem> StockTicketItems { get; set; } = new List<StockTicketItem>();

    public virtual StockTicketStatus StockTicketStatus { get; set; } = null!;

    public virtual ICollection<StockTicketStatusChange> StockTicketStatusChanges { get; set; } = new List<StockTicketStatusChange>();

    public virtual StockTicketType StockTicketType { get; set; } = null!;

    public virtual ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();

    public virtual Warehouse ToWarehouse { get; set; } = null!;

    public virtual ICollection<JobCard> JobCards { get; set; } = new List<JobCard>();

    public virtual ICollection<Photo> Photos { get; set; } = new List<Photo>();
}
