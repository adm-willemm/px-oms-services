using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Warehouse
{
    public Guid Id { get; set; }

    public Guid? CompanyId { get; set; }

    public Guid? PersonId { get; set; }

    public Guid? RegionId { get; set; }

    public Guid? ManagerId { get; set; }

    public int WarehouseTypeId { get; set; }

    public Guid? ParentWarehouseId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string GPSLocation { get; set; } = null!;

    public string? Notes { get; set; }

    public int SageEvoTypeId { get; set; }

    public bool CanReceivePR { get; set; }

    public bool? CanReceive { get; set; }

    public bool? CanDispatch { get; set; }

    public bool AllowBuyInto { get; set; }

    public bool AllowSellFrom { get; set; }

    public bool AllowNegativeStock { get; set; }

    public bool AllowBinLocations { get; set; }

    public int? mig_wh_id { get; set; }

    public int? mig_typ_id { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public bool IsLocked { get; set; }

    public virtual ICollection<ApprovalPerson> ApprovalPeople { get; } = new List<ApprovalPerson>();

    public virtual Company? Company { get; set; }

    public virtual ICollection<CourierDriver> CourierDrivers { get; } = new List<CourierDriver>();

    public virtual ICollection<Inventory> Inventories { get; } = new List<Inventory>();

    public virtual ICollection<Warehouse> InverseParentWarehouse { get; } = new List<Warehouse>();

    public virtual Warehouse? ParentWarehouse { get; set; }

    public virtual Person? Person { get; set; }

    public virtual Region? Region { get; set; }

    public virtual ICollection<StockAudit> StockAudits { get; } = new List<StockAudit>();

    public virtual ICollection<StockTake> StockTakes { get; } = new List<StockTake>();

    public virtual ICollection<StockTicketApprovalEvidence> StockTicketApprovalEvidences { get; } = new List<StockTicketApprovalEvidence>();

    public virtual ICollection<StockTicket> StockTicketFromWarehouses { get; } = new List<StockTicket>();

    public virtual ICollection<StockTicket> StockTicketToWarehouses { get; } = new List<StockTicket>();

    public virtual ICollection<StockTransaction> StockTransactions { get; } = new List<StockTransaction>();

    public virtual ICollection<WarehouseBarcode> WarehouseBarcodes { get; } = new List<WarehouseBarcode>();

    public virtual ICollection<WarehouseCertificate> WarehouseCertificates { get; } = new List<WarehouseCertificate>();

    public virtual ICollection<WarehouseLocation> WarehouseLocations { get; } = new List<WarehouseLocation>();

    public virtual WarehouseType WarehouseType { get; set; } = null!;

    public virtual ICollection<Person> PersonWarehouseAccess { get; } = new List<Person>();
}
