using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class District
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Seat { get; set; } = null!;

    public string MIIFClass { get; set; } = null!;

    public double Area { get; set; }

    public double Population { get; set; }

    public double Density { get; set; }

    public bool IsDistrict { get; set; }

    public bool? IsMetro { get; set; }

    public int ProvinceId { get; set; }

    public int? ParentDistrictId { get; set; }

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<RetailerProfile> RetailerProfiles { get; } = new List<RetailerProfile>();
}
