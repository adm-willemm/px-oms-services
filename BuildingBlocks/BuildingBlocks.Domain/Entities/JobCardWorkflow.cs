using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class JobCardWorkflow
{
    public Guid Id { get; set; }

    public Guid WorkflowId { get; set; }

    public int? JobCardTypeId { get; set; }

    public string? ProcessTypeCode { get; set; }

    public string TypicalRoleType { get; set; } = null!;

    public int? FromStatusId { get; set; }

    public int? JobCardWorkflowActionId { get; set; }

    public int? ToStatusId { get; set; }

    public bool RequireApproval { get; set; }

    public bool? WriteTransaction { get; set; }

    public string CanEdit { get; set; } = null!;

    public string ExtendedActionTypeHandler { get; set; } = null!;

    public string Description { get; set; } = null!;

    public int SortId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual JobCardStatus? FromStatus { get; set; }

    public virtual JobCardType? JobCardType { get; set; }

    public virtual JobCardWorkflowAction? JobCardWorkflowAction { get; set; }

    public virtual JobCardStatus? ToStatus { get; set; }

    public virtual Workflow Workflow { get; set; } = null!;
}
