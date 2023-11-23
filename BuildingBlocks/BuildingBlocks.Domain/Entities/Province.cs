using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Province
{
    public int Id { get; set; }

    public int CountryId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<Address> Addresses { get; } = new List<Address>();

    public virtual Country Country { get; set; } = null!;

    public virtual ICollection<Region> Regions { get; } = new List<Region>();

    public virtual ICollection<Suburb> Suburbs { get; } = new List<Suburb>();
}
