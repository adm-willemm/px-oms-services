using BuildingBlocks.Domain.Entities.StockTicketEntities.Workflow;

namespace BuildingBlocks.Domain.Entities.CaseEntities;

public partial class CRMCaseWorkflow
{
    public Guid WorkflowId { get; set; }
    public int CRMRequestTypeId { get; set; }
    public Guid? CompanyId { get; set; }
    public string StepName { get; set; } = null!;
    public int FromStatusId { get; set; }
    public string Action { get; set; } = null!;
    public int ToStatusId { get; set; }
    public bool RequireApproval { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset Created { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? ModifiedBy { get; set; }
    public virtual CRMRequestType CRMRequestType { get; set; } = null!;
    public virtual Company? Company { get; set; }
    public virtual CRMCaseStatus FromStatus { get; set; } = null!;
    public virtual CRMCaseStatus ToStatus { get; set; } = null!;
    public virtual Workflow Workflow { get; set; } = null!;
}