using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Courier
{
    public Guid CompanyId { get; set; }

    public bool HasSLA { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<CourierDriver> CourierDrivers { get; } = new List<CourierDriver>();
}
