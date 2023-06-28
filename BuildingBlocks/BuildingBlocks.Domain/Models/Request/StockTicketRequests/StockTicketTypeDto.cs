using BuildingBlocks.Domain.Entities.StockTicketEntities;
using BuildingBlocks.Domain.Models.Request.ApprovalRequests;

namespace BuildingBlocks.Domain.Models.Request.StockTicketRequests
{
    public class StockTicketTypeDto : BaseDtoReferenceType<StockTicketTypeDto, StockTicketType>
    {
        public List<StockTicketApprovalHeaderDto> StockTicketApprovalHeaders { get; } = new List<StockTicketApprovalHeaderDto>();
        public List<StockTicketStatusDto> StockTicketStatuses { get; } = new List<StockTicketStatusDto>();
        public List<StockTicketWorkflowDto> StockTicketWorkflows { get; } = new List<StockTicketWorkflowDto>();
        public List<StockTicketDto> StockTickets { get; } = new List<StockTicketDto>();
    }

}
