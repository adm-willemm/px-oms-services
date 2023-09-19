namespace BuildingBlocks.Domain.Entities;

public partial class Photo
{
    public Guid Id { get; set; }

    public string FileName { get; set; } = null!;

    public string ServerPath { get; set; } = null!;

    public string HashId { get; set; } = null!;

    public string MimeType { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<PhotoTag> PhotoTags { get; set; } = new List<PhotoTag>();

    public virtual ICollection<Barcode> Barcodes { get; set; } = new List<Barcode>();

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    public virtual ICollection<JobCard> JobCards { get; set; } = new List<JobCard>();

    public virtual ICollection<Product> Products { get; set; } = new List<Product>();

    public virtual ICollection<StockTicket> StockTickets { get; set; } = new List<StockTicket>();
}
