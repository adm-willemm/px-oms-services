using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseWorkflow
{
    public Guid Id { get; set; }

    public Guid WorkflowId { get; set; }

    public int CRMRequestTypeId { get; set; }

    public Guid? CompanyId { get; set; }

    public string StepName { get; set; } = null!;

    public int FromStatusId { get; set; }

    public int? CRMCaseWorkFlowActionId { get; set; }

    public string Action { get; set; } = null!;

    public int ToStatusId { get; set; }

    public bool RequireApproval { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual CRMCaseWorkflowAction? CRMCaseWorkFlowAction { get; set; }

    public virtual Workflow Workflow { get; set; } = null!;
}
