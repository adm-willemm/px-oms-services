using BuildingBlocks.Domain.Entities.StockTicketEntities.Workflow;

namespace BuildingBlocks.Domain.Models.Request.StockTicketRequests
{
    public class WorkflowDto : BaseDtoType<WorkflowDto, Workflow>
    {
        public int WorkflowTypeId { get; set; }
        public int WorkflowStatusId { get; set; }

        public StockTicketWorkflowDto? StockTicketWorkflow { get; set; }
        public WorkflowStatusDto WorkflowStatus { get; set; } = null!;
        public WorkflowTypeDto WorkflowType { get; set; } = null!;
    }
    public class WorkflowStatusDto : BaseDtoReferenceType<WorkflowStatusDto, WorkflowStatus>
    {
        public int WorkflowTypeId { get; set; }

        public WorkflowTypeDto WorkflowType { get; set; } = null!;
        public List<WorkflowDto> Workflows { get; } = new List<WorkflowDto>();
    }
    public class WorkflowTypeDto : BaseDtoReferenceType<WorkflowTypeDto, WorkflowType>
    {
        public List<WorkflowStatusDto> WorkflowStatuses { get; } = new List<WorkflowStatusDto>();
        public List<WorkflowDto> Workflows { get; } = new List<WorkflowDto>();
    }
}
