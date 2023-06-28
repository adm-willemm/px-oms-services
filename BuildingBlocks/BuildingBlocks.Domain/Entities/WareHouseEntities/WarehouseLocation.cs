using BuildingBlocks.Domain.Entities.InventoryEntities;

namespace BuildingBlocks.Domain.Entities.WareHouseEntities;

public partial class WarehouseLocation
{
    public Guid Id { get; set; }

    public Guid WarehouseId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Store { get; set; } = null!;

    public string BinNumber { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<Inventory> Inventories { get; } = new List<Inventory>();

    public virtual ICollection<InventoryWarehouseLocation> InventoryWarehouseLocations { get; } = new List<InventoryWarehouseLocation>();

    public virtual WareHouse Warehouse { get; set; } = null!;

    public virtual WarehouseLocationBarcode? WarehouseLocationBarcode { get; set; }
}
