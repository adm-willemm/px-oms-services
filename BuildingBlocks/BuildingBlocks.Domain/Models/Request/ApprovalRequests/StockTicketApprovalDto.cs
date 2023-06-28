using BuildingBlocks.Domain.Entities.ApprovalEntities;
using BuildingBlocks.Domain.Entities.StockTicketEntities;
using BuildingBlocks.Domain.Models.Request.StockTicketRequests;

namespace BuildingBlocks.Domain.Models.Request.ApprovalRequests
{
    public class StockTicketApprovalDto : BaseDtoType<StockTicketApprovalDto, StockTicketApproval>
    {
        public Guid ApprovalHeaderId { get; set; }
        public Guid ApprovalEvidenceId { get; set; }
        public Guid StockTicketId { get; set; }

        public ApprovalEvidenceDto ApprovalEvidence { get; set; } = null!;
        public StockTicketApprovalHeaderDto ApprovalHeader { get; set; } = null!;
        public StockTicketDto StockTicket { get; set; } = null!;
    }
    public class StockTicketApprovalHeaderDto : BaseDtoType<StockTicketApprovalHeaderDto, StockTicketApprovalHeader>
    {
        public Guid ApprovalHeaderId { get; set; }
        public int StockTicketTypeId { get; set; }

        public ApprovalHeader ApprovalHeader { get; set; } = null!;
        public List<StockTicketApprovalDto> StockTicketApprovals { get; } = new List<StockTicketApprovalDto>();
        public StockTicketTypeDto StockTicketType { get; set; } = null!;
    }
}
