using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Supplier
{
    public Guid CompanyId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public virtual Company Company { get; set; } = null!;

    public virtual ICollection<Product> Products { get; } = new List<Product>();
}
