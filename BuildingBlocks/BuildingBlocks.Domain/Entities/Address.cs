using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Address
{
    public Guid Id { get; set; }

    public Guid? CompanyId { get; set; }

    public Guid? PersonId { get; set; }

    public int? AddressTypeId { get; set; }

    public bool? IsPrimary { get; set; }

    public Guid RegionId { get; set; }

    public string Line1 { get; set; } = null!;

    public string? Line2 { get; set; }

    public string? Line3 { get; set; }

    public string? Line4 { get; set; }

    public string? PostalCode { get; set; }

    public string? City { get; set; }

    public int? ProvinceId { get; set; }

    public string? GPSCoOrdinates { get; set; }

    public int? SalesAreaId { get; set; } = null!;

    public int? mig_addr_id { get; set; }

    public bool IsDeleted { get; set; }

    public bool? IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual AddressType? AddressType { get; set; }

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();

    public virtual Company? Company { get; set; }

    public virtual Person? Person { get; set; }

    public virtual Province? Province { get; set; }

    public virtual SalesArea? SalesArea { get; set; } = null!;
}
