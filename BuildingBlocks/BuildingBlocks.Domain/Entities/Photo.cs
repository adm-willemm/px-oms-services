using BuildingBlocks.Domain.Entities.InventoryEntities;
using BuildingBlocks.Domain.Entities.StockTicketEntities;
using BuildingBlocks.Domain.Entities.UtilitiesEntities.BarcodeEntities;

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

    public virtual ICollection<PhotoTag> PhotoTags { get; } = new List<PhotoTag>();

    public virtual ICollection<Barcode> Barcodes { get; } = new List<Barcode>();

    public virtual ICollection<Inventory> Inventories { get; } = new List<Inventory>();

    public virtual ICollection<JobCard> JobCards { get; } = new List<JobCard>();

    public virtual ICollection<Product> Products { get; } = new List<Product>();

    public virtual ICollection<StockTicket> StockTickets { get; } = new List<StockTicket>();
}
