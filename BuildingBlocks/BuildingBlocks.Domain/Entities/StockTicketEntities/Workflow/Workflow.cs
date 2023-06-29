using BuildingBlocks.Domain.Entities.CaseEntities;

namespace BuildingBlocks.Domain.Entities.StockTicketEntities.Workflow
{
    public partial class Workflow
    {
        public Guid Id { get; set; }

        public int WorkflowTypeId { get; set; }

        public int WorkflowStatusId { get; set; }

        public Guid? ModifiedBy { get; set; }

        public bool IsActive { get; set; }

        public DateTimeOffset Created { get; set; }

        public Guid CreatedBy { get; set; }

        public DateTimeOffset? Modified { get; set; }

        public bool IsDeleted { get; set; }
        public virtual CRMCaseWorkflow? CRMCaseWorkflow { get; set; }

        public virtual StockTicketWorkflow? StockTicketWorkflow { get; set; }

        public virtual WorkflowStatus WorkflowStatus { get; set; } = null!;

        public virtual WorkflowType WorkflowType { get; set; } = null!;
    }
}
