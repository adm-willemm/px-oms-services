using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyAddress
{
    public Guid CompanyId { get; set; }

    public Guid AddressId { get; set; }

    public int AddressTypeId { get; set; }

    public bool IsPrimary { get; set; }

    public virtual Address Address { get; set; } = null!;

    public virtual AddressType AddressType { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;
}
