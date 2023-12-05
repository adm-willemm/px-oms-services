using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyContactPerson
{
    public Guid CompanyId { get; set; }

    public Guid PersonId { get; set; }

    public int ContactTypeId { get; set; }

    public bool IsPrimary { get; set; }

    public int? mig_per_id { get; set; }

    public string? mig_per_typ { get; set; }

    public virtual Company Company { get; set; } = null!;

    public virtual ContactType ContactType { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
