namespace BuildingBlocks.Domain.Entities;

public partial class Warehouse
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public Guid RegionId { get; set; }

    public int WarehouseTypeId { get; set; }

    public Guid? ParentWarehouseId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string GPSLocation { get; set; } = null!;

    public string? Notes { get; set; }

    public int SageEvoTypeId { get; set; }

    public bool CanReceivePR { get; set; }

    public bool CanReceive { get; set; }

    public bool CanDispatch { get; set; }

    public bool AllowBuyInto { get; set; }

    public bool AllowSellFrom { get; set; }

    public bool AllowNegativeStock { get; set; }

    public bool AllowBinLocations { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<ApprovalHeader> ApprovalHeaders { get; set; } = new List<ApprovalHeader>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<Inventory> Inventories { get; set; } = new List<Inventory>();

    public virtual ICollection<Warehouse> InverseParentWarehouse { get; set; } = new List<Warehouse>();

    public virtual ICollection<MobileWarehouse> MobileWarehouses { get; set; } = new List<MobileWarehouse>();

    public virtual Warehouse? ParentWarehouse { get; set; }

    public virtual Region Region { get; set; } = null!;

    public virtual ICollection<StockTake> StockTakes { get; set; } = new List<StockTake>();

    public virtual ICollection<StockTicket> StockTicketFromWarehouses { get; set; } = new List<StockTicket>();

    public virtual ICollection<StockTicket> StockTicketToWarehouses { get; set; } = new List<StockTicket>();

    public virtual ICollection<StockTicketWorkflow> StockTicketWorkflows { get; set; } = new List<StockTicketWorkflow>();

    public virtual ICollection<StockTransaction> StockTransactions { get; set; } = new List<StockTransaction>();

    public virtual ICollection<WarehouseBarcode> WarehouseBarcodes { get; set; } = new List<WarehouseBarcode>();

    public virtual ICollection<WarehouseCertificate> WarehouseCertificates { get; set; } = new List<WarehouseCertificate>();

    public virtual ICollection<WarehouseLocation> WarehouseLocations { get; set; } = new List<WarehouseLocation>();

    public virtual WarehouseType WarehouseType { get; set; } = null!;
}
