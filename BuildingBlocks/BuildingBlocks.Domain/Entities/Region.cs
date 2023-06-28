using BuildingBlocks.Domain.Entities.WareHouseEntities;

namespace BuildingBlocks.Domain.Entities;

public partial class Region
{
    public Guid Id { get; set; }

    public int CountryId { get; set; }

    public int ProvinceId { get; set; }

    public string? SubDistrict { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<Address> Addresses { get; } = new List<Address>();

    public virtual ICollection<Company> Companies { get; } = new List<Company>();

    public virtual Country Country { get; set; } = null!;

    public virtual Province Province { get; set; } = null!;

    public virtual ICollection<WareHouse> Warehouses { get; } = new List<WareHouse>();

    public virtual ICollection<Suburb> Suburbs { get; } = new List<Suburb>();
}
