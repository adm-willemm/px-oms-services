using BuildingBlocks.Domain.Entities.InventoryEntities;

namespace BuildingBlocks.Domain.Entities;

public partial class Manufacturer
{
    public Guid Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<Product> Products { get; } = new List<Product>();
}
