using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyWorkflow
{
    public Guid Id { get; set; }

    public Guid WorkflowId { get; set; }

    public string ProcessTypeCode { get; set; } = null!;

    public int? ContextId { get; set; }

    public int? FromStatusId { get; set; }

    public int CompanyWorkflowActionId { get; set; }

    public int ToStatusId { get; set; }

    public bool RequireApproval { get; set; }

    public string ExtendedActionTypeHandler { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual CompanyWorkflowAction CompanyWorkflowAction { get; set; } = null!;

    public virtual CompanyStatus? FromStatus { get; set; }

    public virtual CompanyStatus ToStatus { get; set; } = null!;

    public virtual Workflow Workflow { get; set; } = null!;
}
