using BuildingBlocks.Domain.Entities.StockTicketEntities;
using BuildingBlocks.Domain.Models.Request.ApprovalRequests;

namespace BuildingBlocks.Domain.Models.Request.StockTicketRequests
{
    public class StockTicketDto : BaseDtoType<StockTicketDto, StockTicket>
    {
        public int StockTicketTypeId { get; set; }
        public int StockTicketStatusId { get; set; }
        public string Description { get; set; } = null!;
        public string TrackingNo { get; set; } = null!;
        public string TicketNo { get; set; } = null!;
        public string HashId { get; set; } = null!;
        public Guid FromWarehouseId { get; set; }
        public Guid ToWarehouseId { get; set; }
        public string Notes { get; set; } = null!;
        public Guid? ParentId { get; set; }

        public WarehouseDto FromWarehouse { get; set; } = null!;
        public WarehouseDto ToWarehouse { get; set; } = null!;
        public List<StockTicketApprovalDto> StockTicketApprovals { get; } = new List<StockTicketApprovalDto>();
        public List<StockTicketItemDto> StockTicketItems { get; } = new List<StockTicketItemDto>();
        public StockTicketStatusDto StockTicketStatus { get; set; } = null!;
        public List<StockTicketStatusChangeDto> StockTicketStatusChanges { get; } = new List<StockTicketStatusChangeDto>();
        public StockTicketTypeDto StockTicketType { get; set; } = null!;
        public List<StockTransactionDto> StockTransactions { get; } = new List<StockTransactionDto>();
        public List<JobCardDto> JobCards { get; } = new List<JobCardDto>();
        public List<PhotoDto> Photos { get; } = new List<PhotoDto>();
    }

    public class StockTicketItemDto : BaseDtoType<StockTicketItemDto, StockTicketItem>
    {
        public Guid StockTicketId { get; set; }
        public int StockTicketItemStatusId { get; set; }
        public Guid ProductId { get; set; }
        public Guid InventoryId { get; set; }
        public int Quantity { get; set; }
        public string Notes { get; set; } = null!;

        public InventoryDto? Inventory { get; set; }
        public ProductDto Product { get; set; } = null!;
        public StockTicketDto StockTicket { get; set; } = null!;
    }
    public class StockTicketItemStatusDto : BaseDtoReferenceType<StockTicketItemStatusDto, StockTicketItemStatus>
    {
        public int StockTicketTypeId { get; set; }

        public List<StockTicketItemDto> StockTicketItems { get; } = new List<StockTicketItemDto>();
    }
    public class StockTicketStatusDto : BaseDtoReferenceType<StockTicketStatusDto, StockTicketStatus>
    {
        public int StockTicketTypeId { get; set; }

        public List<StockTicketStatusChangeDto> StockTicketStatusChanges { get; } = new List<StockTicketStatusChangeDto>();
        public StockTicketTypeDto StockTicketType { get; set; } = null!;
        //public List<StockTicketWorkflowDto> StockTicketWorkflowFromStatuses { get; } = new List<StockTicketWorkflowDto>();
        //public List<StockTicketWorkflowDto> StockTicketWorkflowToStatuses { get; } = new List<StockTicketWorkflowDto>();
        public List<StockTicketDto> StockTickets { get; } = new List<StockTicketDto>();
    }
    public class StockTicketStatusChangeDto : BaseDtoReferenceType<StockTicketStatusChangeDto, StockTicketStatusChange>
    {
        public bool IsDeleted { get; set; }
        public Guid StockTicketId { get; set; }
        public int StockTicketStatusId { get; set; }

        public StockTicketDto StockTicket { get; set; } = null!;
        public StockTicketStatusDto StockTicketStatus { get; set; } = null!;
    }
}
