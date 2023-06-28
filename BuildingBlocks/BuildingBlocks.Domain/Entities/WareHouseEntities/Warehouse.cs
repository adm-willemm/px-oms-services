using BuildingBlocks.Domain.Entities.ApprovalEntities;
using BuildingBlocks.Domain.Entities.InventoryEntities;
using BuildingBlocks.Domain.Entities.StockTicketEntities;

namespace BuildingBlocks.Domain.Entities.WareHouseEntities;

public partial class WareHouse 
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

    public virtual ICollection<ApprovalHeader> ApprovalHeaders { get; } = new List<ApprovalHeader>();

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<Inventory> Inventories { get; } = new List<Inventory>();

    public virtual ICollection<WareHouse> InverseParentWarehouse { get; } = new List<WareHouse>();

    public virtual ICollection<MobileWarehouse> MobileWarehouses { get; } = new List<MobileWarehouse>();

    public virtual WareHouse? ParentWarehouse { get; set; }

    public virtual Region Region { get; set; } = null!;

    public virtual ICollection<StockTake> StockTakes { get; } = new List<StockTake>();

    public virtual ICollection<StockTicket> StockTicketFromWarehouses { get; } = new List<StockTicket>();

    public virtual ICollection<StockTicket> StockTicketToWarehouses { get; } = new List<StockTicket>();

    public virtual ICollection<StockTicketWorkflow> StockTicketWorkflows { get; } = new List<StockTicketWorkflow>();

    public virtual ICollection<StockTransaction> StockTransactions { get; } = new List<StockTransaction>();

    public virtual ICollection<WarehouseBarcode> WarehouseBarcodes { get; } = new List<WarehouseBarcode>();

    public virtual ICollection<WarehouseCertificate> WarehouseCertificates { get; } = new List<WarehouseCertificate>();

    public virtual ICollection<WarehouseLocation> WarehouseLocations { get; } = new List<WarehouseLocation>();

    public virtual WarehouseType WarehouseType { get; set; } = null!;
}
