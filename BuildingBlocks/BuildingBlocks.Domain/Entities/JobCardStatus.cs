using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardStatus
{
    public int Id { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<JobCardOperatingTime> JobCardOperatingTimes { get; } = new List<JobCardOperatingTime>();

    public virtual ICollection<JobCardStatusChange> JobCardStatusChanges { get; } = new List<JobCardStatusChange>();

    public virtual ICollection<JobCardWorkflow> JobCardWorkflowFromStatuses { get; } = new List<JobCardWorkflow>();

    public virtual ICollection<JobCardWorkflow> JobCardWorkflowToStatuses { get; } = new List<JobCardWorkflow>();

    public virtual ICollection<JobCard> JobCards { get; } = new List<JobCard>();
}
