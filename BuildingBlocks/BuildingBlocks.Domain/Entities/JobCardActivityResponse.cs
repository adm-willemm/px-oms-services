using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardActivityResponse
{
    public Guid JobCardId { get; set; }

    public Guid JobCardActivityId { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual JobCard JobCard { get; set; } = null!;

    public virtual JobCardActivity JobCardActivity { get; set; } = null!;
}
