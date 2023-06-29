using BuildingBlocks.Domain.Entities.CaseEntities;
using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMRequestType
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

    public virtual ICollection<CRMCaseWorkflow> CRMCaseWorkflows { get; } = new List<CRMCaseWorkflow>();

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();

    public virtual ICollection<CRMTypeRequestCategoryItemMap> CRMTypeRequestCategoryItemMaps { get; } = new List<CRMTypeRequestCategoryItemMap>();
}
