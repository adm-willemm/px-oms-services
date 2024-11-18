using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardActivityItemResponse
{
    public Guid Id { get; set; }

    public Guid JobCardId { get; set; }

    public Guid JobCardActivityItemId { get; set; }

    public string ResponseValue { get; set; } = null!;

    public bool? IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual JobCard JobCard { get; set; } = null!;

    public virtual JobCardActivityItem JobCardActivityItem { get; set; } = null!;

    public virtual ICollection<JobCardActivityItemResponseDocument> JobCardActivityItemResponseDocuments { get; } = new List<JobCardActivityItemResponseDocument>();
}
