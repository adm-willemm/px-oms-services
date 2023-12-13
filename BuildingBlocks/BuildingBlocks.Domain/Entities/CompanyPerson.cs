using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyPerson
{
    public Guid CompanyId { get; set; }

    public Guid PersonId { get; set; }

    public bool? IsCompanyContact { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
