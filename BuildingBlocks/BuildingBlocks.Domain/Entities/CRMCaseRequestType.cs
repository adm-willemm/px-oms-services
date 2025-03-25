using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseRequestType
{
    public int Id { get; set; }

    public int? CaseCategoryId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public bool CreateJobCard { get; set; }

    public int? JobCardTypeId { get; set; }

    public bool Internal { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCaseClassificationCategoryRequestType> CRMCaseClassificationCategoryRequestTypes { get; } = new List<CRMCaseClassificationCategoryRequestType>();

    public virtual ICollection<CRMCaseClassification> CRMCaseClassifications { get; } = new List<CRMCaseClassification>();

    public virtual ICollection<CRMCaseServiceRequestCategoryMap> CRMCaseServiceRequestCategoryMaps { get; } = new List<CRMCaseServiceRequestCategoryMap>();

    public virtual ICollection<CRMCaseWorkflow> CRMCaseWorkflows { get; } = new List<CRMCaseWorkflow>();

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();

    public virtual CRMCaseCategory? CaseCategory { get; set; }

    public virtual JobCardType? JobCardType { get; set; }
}
