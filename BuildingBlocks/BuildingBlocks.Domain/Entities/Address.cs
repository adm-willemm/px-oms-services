using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Address
{
    public Guid Id { get; set; }

    public Guid RegionId { get; set; }

    public string Line1 { get; set; } = null!;

    public string Line2 { get; set; } = null!;

    public string Line3 { get; set; } = null!;

    public string Line4 { get; set; } = null!;

    public string PostalCode { get; set; } = null!;

    public string? City { get; set; }

    public int? ProvinceId { get; set; }

    public string GPSCoOrdinates { get; set; } = null!;

    public string SalesArea { get; set; } = null!;

    public int? mig_addr_id { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();

    public virtual ICollection<CompanyAddress> CompanyAddresses { get; } = new List<CompanyAddress>();

    public virtual Province? Province { get; set; }
}
