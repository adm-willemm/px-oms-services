using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class PersonContactDetail
{
    public Guid PersonId { get; set; }

    public Guid ContactDetailId { get; set; }

    public bool IsPrimary { get; set; }

    public virtual ContactDetail ContactDetail { get; set; } = null!;

    public virtual Person Person { get; set; } = null!;
}
