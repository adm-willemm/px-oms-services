using BuildingBlocks.Domain.Entities.CaseEntities;
using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMTypeRequestCategoryItemMap
{
    public int Id { get; set; }

    public int? CRMServiceTypeId { get; set; }

    public int? CRMRequestTypeId { get; set; }

    public int? CRMCaseCategoryId { get; set; }

    public int? CRMServiceCaseItemId { get; set; }

    public int SortId { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual CRMCaseCategory? CRMCaseCategory { get; set; }

    public virtual CRMRequestType? CRMRequestType { get; set; }

    public virtual CRMServiceCaseItem? CRMServiceCaseItem { get; set; }

    public virtual CRMServiceType? CRMServiceType { get; set; }
}
