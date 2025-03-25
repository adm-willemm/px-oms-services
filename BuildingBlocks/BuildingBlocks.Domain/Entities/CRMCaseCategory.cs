using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseCategory
{
    public int Id { get; set; }

    public int? ChannelId { get; set; }

    public string Code { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCaseClassificationCategoryRequestType> CRMCaseClassificationCategoryRequestTypes { get; } = new List<CRMCaseClassificationCategoryRequestType>();

    public virtual ICollection<CRMCaseClassificationChannelCategory> CRMCaseClassificationChannelCategories { get; } = new List<CRMCaseClassificationChannelCategory>();

    public virtual ICollection<CRMCaseClassification> CRMCaseClassifications { get; } = new List<CRMCaseClassification>();

    public virtual ICollection<CRMCaseRequestType> CRMCaseRequestTypes { get; } = new List<CRMCaseRequestType>();

    public virtual ICollection<CRMCaseServiceRequestCategoryMap> CRMCaseServiceRequestCategoryMaps { get; } = new List<CRMCaseServiceRequestCategoryMap>();

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();

    public virtual CRMCaseChannel? Channel { get; set; }
}
