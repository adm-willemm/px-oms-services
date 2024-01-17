using System;
using System.Collections.Generic;

namespace BuildingBlocks.Domain.Entities;

public partial class CompanyStatus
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

    public virtual ICollection<Company> Companies { get; } = new List<Company>();

    public virtual ICollection<CompanyStatusChange> CompanyStatusChanges { get; } = new List<CompanyStatusChange>();

    public virtual ICollection<CompanyWorkflow> CompanyWorkflowFromStatuses { get; } = new List<CompanyWorkflow>();

    public virtual ICollection<CompanyWorkflow> CompanyWorkflowToStatuses { get; } = new List<CompanyWorkflow>();
}
