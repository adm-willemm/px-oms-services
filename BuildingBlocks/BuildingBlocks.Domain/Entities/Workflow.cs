using System.Text.Json.Serialization;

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


    [JsonIgnore]
    public virtual ICollection<CRMCaseWorkflow> CRMCaseWorkflows { get; set; } = new List<CRMCaseWorkflow>();

    public virtual ICollection<StockTicketWorkflow> StockTicketWorkflows { get; set; } = new List<StockTicketWorkflow>();


    [JsonIgnore]
    public virtual WorkflowType WorkflowType { get; set; } = null!;
}
