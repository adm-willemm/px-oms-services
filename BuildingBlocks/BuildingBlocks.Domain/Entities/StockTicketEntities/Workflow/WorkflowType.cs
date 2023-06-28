namespace BuildingBlocks.Domain.Entities.StockTicketEntities.Workflow
{
    public partial class WorkflowType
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

        public virtual ICollection<WorkflowStatus> WorkflowStatuses { get; } = new List<WorkflowStatus>();

        public virtual ICollection<Workflow> Workflows { get; } = new List<Workflow>();
    }
}
