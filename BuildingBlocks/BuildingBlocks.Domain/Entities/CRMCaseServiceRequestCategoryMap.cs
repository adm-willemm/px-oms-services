using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseServiceRequestCategoryMap
{
    public int Id { get; set; }

    public int CRMCaseServiceTypeId { get; set; }

    public int CRMCaseRequestTypeId { get; set; }

    public int? CRMCaseCategoryId { get; set; }

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual CRMCaseCategory? CRMCaseCategory { get; set; }

    public virtual CRMCaseRequestType CRMCaseRequestType { get; set; } = null!;

    public virtual CRMCaseServiceType CRMCaseServiceType { get; set; } = null!;
}
