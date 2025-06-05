using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Region
{
    public Guid Id { get; set; }

    public int CountryId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int? ProvinceId { get; set; }

    public string? SubDistrict { get; set; }

    public string? MagisterialDistrict { get; set; }

    public string? PostalCode { get; set; }

    public int? mig_mag_district_id { get; set; }

    public int? mig_district_id { get; set; }

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public bool IsPrimary { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();

    public virtual ICollection<Company> Companies { get; } = new List<Company>();

    public virtual Country Country { get; set; } = null!;

    public virtual ICollection<DailyStartEndTime> DailyStartEndTimes { get; } = new List<DailyStartEndTime>();

    public virtual Province? Province { get; set; }

    public virtual ICollection<VehicleAllocation> VehicleAllocations { get; } = new List<VehicleAllocation>();

    public virtual ICollection<Warehouse> Warehouses { get; } = new List<Warehouse>();

    public virtual ICollection<Suburb> Suburbs { get; } = new List<Suburb>();
}
