using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardDocument
{
    public Guid JobCardId { get; set; }

    public Guid DocumentId { get; set; }

    public Guid? JobCardActivityItemId { get; set; }

    public Guid ReferenceNo { get; set; }

    public virtual Document Document { get; set; } = null!;

    public virtual JobCard JobCard { get; set; } = null!;

    public virtual JobCardActivityItem? JobCardActivityItem { get; set; }
}
