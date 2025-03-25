using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseWorkflow
{
    public Guid Id { get; set; }

    public Guid WorkflowId { get; set; }

    public string? ProcessTypeCode { get; set; }

    public string? TypicalRoleType { get; set; }

    public int? CRMCaseTypeId { get; set; }

    public int? CRMRequestTypeId { get; set; }

    public int FromStatusId { get; set; }

    public int CRMCaseWorkFlowActionId { get; set; }

    public int ToStatusId { get; set; }

    public bool? RequireApproval { get; set; }

    public bool? CanEdit { get; set; }

    public string? ExtendedActionTypeHandler { get; set; }

    public string? Description { get; set; }

    public int? SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual CRMCaseType? CRMCaseType { get; set; }

    public virtual CRMCaseWorkflowAction CRMCaseWorkFlowAction { get; set; } = null!;

    public virtual CRMCaseRequestType? CRMRequestType { get; set; }

    public virtual CRMCaseStatus FromStatus { get; set; } = null!;

    public virtual CRMCaseStatus ToStatus { get; set; } = null!;

    public virtual Workflow Workflow { get; set; } = null!;
}
