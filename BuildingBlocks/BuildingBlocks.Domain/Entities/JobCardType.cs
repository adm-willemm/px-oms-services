using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardType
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

    public virtual ICollection<CRMCaseClassificationCategoryRequestType> CRMCaseClassificationCategoryRequestTypes { get; } = new List<CRMCaseClassificationCategoryRequestType>();

    public virtual ICollection<CRMCaseClassification> CRMCaseClassifications { get; } = new List<CRMCaseClassification>();

    public virtual ICollection<CRMCaseRequestType> CRMCaseRequestTypes { get; } = new List<CRMCaseRequestType>();

    public virtual ICollection<JobCardActivity> JobCardActivities { get; } = new List<JobCardActivity>();

    public virtual ICollection<JobCardActivityWorkflow> JobCardActivityWorkflows { get; } = new List<JobCardActivityWorkflow>();

    public virtual ICollection<JobCardWorkflow> JobCardWorkflows { get; } = new List<JobCardWorkflow>();

    public virtual ICollection<JobCard> JobCards { get; } = new List<JobCard>();

    public virtual ICollection<Questionnaire> Questionnaires { get; } = new List<Questionnaire>();
}
