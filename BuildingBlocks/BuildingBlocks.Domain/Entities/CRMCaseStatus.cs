using BuildingBlocks.Domain.Entities.CaseEntities;

namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseStatus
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

    public virtual ICollection<CRMCaseStatusChange> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChange>();
    public virtual ICollection<CRMCaseWorkflow> CRMCaseWorkflowFromStatuses { get; } = new List<CRMCaseWorkflow>();
    public virtual ICollection<CRMCaseWorkflow> CRMCaseWorkflowToStatuses { get; } = new List<CRMCaseWorkflow>();

    public virtual ICollection<CRMCase> CRMCases { get; } = new List<CRMCase>();
}
