using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardActivityItem
{
    public Guid Id { get; set; }

    public Guid JobCardActivityId { get; set; }

    public int JobCardActivitySectionId { get; set; }

    public string Description { get; set; } = null!;

    public string ControlTypeName { get; set; } = null!;

    public string ValueTypeName { get; set; } = null!;

    public int Photos { get; set; }

    public bool Madatory { get; set; }

    public string BindTo { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual JobCardActivity JobCardActivity { get; set; } = null!;

    public virtual ICollection<JobCardActivityItemResponse> JobCardActivityItemResponses { get; } = new List<JobCardActivityItemResponse>();

    public virtual JobCardActivitySection JobCardActivitySection { get; set; } = null!;

    public virtual ICollection<JobCardDocument> JobCardDocuments { get; } = new List<JobCardDocument>();
}
