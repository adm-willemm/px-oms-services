using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class Workflow
{
    public Guid Id { get; set; }

    public int WorkflowTypeId { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<CRMCaseWorkflow> CRMCaseWorkflows { get; } = new List<CRMCaseWorkflow>();

    public virtual ICollection<CompanyWorkflow> CompanyWorkflows { get; } = new List<CompanyWorkflow>();

    public virtual ICollection<JobCardActivityWorkflow> JobCardActivityWorkflows { get; } = new List<JobCardActivityWorkflow>();

    public virtual ICollection<JobCardWorkflow> JobCardWorkflows { get; } = new List<JobCardWorkflow>();

    public virtual ICollection<StockTicketWorkflow> StockTicketWorkflows { get; } = new List<StockTicketWorkflow>();

    public virtual WorkflowType WorkflowType { get; set; } = null!;
}
