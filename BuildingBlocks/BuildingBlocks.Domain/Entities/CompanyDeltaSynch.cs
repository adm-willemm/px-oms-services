using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyDeltaSynch
{
    public Guid Id { get; set; }

    public Guid CompanyId { get; set; }

    public DateTime SynchDate { get; set; }

    public bool IsComplete { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }
}
