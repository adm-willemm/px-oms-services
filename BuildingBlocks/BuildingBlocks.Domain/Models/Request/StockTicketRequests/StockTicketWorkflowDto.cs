using BuildingBlocks.Domain.Entities.StockTicketEntities;

namespace BuildingBlocks.Domain.Models.Request.StockTicketRequests
{
    public class StockTicketWorkflowDto : BaseDtoType<StockTicketWorkflowDto, StockTicketWorkflow>
    {
        public Guid WorkflowId { get; set; }
        public Guid? WarehouseId { get; set; }
        public int StockTicketTypeId { get; set; }
        public string StepName { get; set; } = null!;
        public int FromStatusId { get; set; }
        public string Action { get; set; } = null!;
        public int ToStatusId { get; set; }
        public bool RequireApproval { get; set; }

        public StockTicketStatusDto FromStatus { get; set; } = null!;
        public StockTicketTypeDto StockTicketType { get; set; } = null!;
        public StockTicketStatusDto ToStatus { get; set; } = null!;
        public WarehouseDto? Warehouse { get; set; }
        public WorkflowDto Workflow { get; set; } = null!;
    }

}
