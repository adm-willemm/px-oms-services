using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardActivity
{
    public Guid Id { get; set; }

    public int JobCardTypeId { get; set; }

    public string Description { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<JobCardActivityItem> JobCardActivityItems { get; } = new List<JobCardActivityItem>();

    public virtual ICollection<JobCardActivityResponse> JobCardActivityResponses { get; } = new List<JobCardActivityResponse>();

    public virtual JobCardType JobCardType { get; set; } = null!;
}
