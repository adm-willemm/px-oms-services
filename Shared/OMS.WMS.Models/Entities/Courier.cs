using System;
using System.Collections.Generic;

namespace OMS.WMS.Models.Entities;

public partial class Courier
{
    public Guid CompanyId { get; set; }

    public bool HasSLA { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<CourierDriver> CourierDrivers { get; } = new List<CourierDriver>();
}
