using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class Warehouse
{
    public Guid Id { get; set; }

    public Guid RegionId { get; set; }

    public int WarehouseTypeId { get; set; }

    public Guid? ParentWarehouseId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string GPSLocation { get; set; } = null!;

    public string? Notes { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<ApprovalHeader> ApprovalHeaders { get; } = new List<ApprovalHeader>();

    public virtual ICollection<CourierWarehouse> CourierWarehouses { get; } = new List<CourierWarehouse>();

    public virtual ICollection<Inventory> Inventories { get; } = new List<Inventory>();

    public virtual ICollection<Warehouse> InverseParentWarehouse { get; } = new List<Warehouse>();

    public virtual ICollection<MobileWarehouse> MobileWarehouses { get; } = new List<MobileWarehouse>();

    public virtual Warehouse? ParentWarehouse { get; set; }

    public virtual Region Region { get; set; } = null!;

    public virtual ICollection<RetailerWarehouse> RetailerWarehouses { get; } = new List<RetailerWarehouse>();

    public virtual ICollection<StockTake> StockTakes { get; } = new List<StockTake>();

    public virtual ICollection<StockTicket> StockTicketFromWarehouses { get; } = new List<StockTicket>();

    public virtual ICollection<StockTicket> StockTicketToWarehouses { get; } = new List<StockTicket>();

    public virtual ICollection<StockTicketWorkflow> StockTicketWorkflows { get; } = new List<StockTicketWorkflow>();

    public virtual ICollection<StockTransaction> StockTransactions { get; } = new List<StockTransaction>();

    public virtual ICollection<WarehouseBarcode> WarehouseBarcodes { get; } = new List<WarehouseBarcode>();

    public virtual ICollection<WarehouseCertificate> WarehouseCertificates { get; } = new List<WarehouseCertificate>();

    public virtual ICollection<WarehouseDocument> WarehouseDocuments { get; } = new List<WarehouseDocument>();

    public virtual ICollection<WarehouseLocation> WarehouseLocations { get; } = new List<WarehouseLocation>();

    public virtual WarehouseType WarehouseType { get; set; } = null!;

    public virtual ICollection<Address> Addresses { get; } = new List<Address>();

    public virtual ICollection<ContactPerson> ContactPeople { get; } = new List<ContactPerson>();

    public virtual ICollection<User> Users { get; } = new List<User>();
}
