using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Entities.ApprovalEntities;
using BuildingBlocks.Domain.Entities.WareHouseEntities;

namespace BuildingBlocks.Domain.Models.Request.ApprovalRequests
{
    public class ApprovalEvidenceDto : BaseDtoType<ApprovalEvidenceDto, ApprovalEvidence>
    {
        public Guid ApprovalHeaderId { get; set; }
        public Guid ApprovalRequiredAuthId { get; set; }
        public int ApprovalEvidenceStatusId { get; set; }
        public string ActionRequestUrl { get; set; } = null!;
        public string DigitalSignature { get; set; } = null!;
        public string? Note { get; set; }

        public IList<ApprovalEvidenceStatusChange> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChange>();
        public IList<JobCardApprovalDto> JobCardApprovals { get; } = new List<JobCardApprovalDto>();
        public IList<StockTakeApprovalDto> StockTakeApprovals { get; } = new List<StockTakeApprovalDto>();
        public IList<StockTicketApprovalDto> StockTicketApprovals { get; } = new List<StockTicketApprovalDto>();
    }
    public class ApprovalEvidenceStatusDto : BaseDtoReferenceType<ApprovalEvidenceStatusDto, ApprovalEvidenceStatus>
    {
        public List<ApprovalEvidenceStatusChangeDto> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChangeDto>();
    }
    public class ApprovalEvidenceStatusChangeDto : BaseDtoType<ApprovalEvidenceStatusChangeDto, ApprovalEvidenceStatusChange>
    {
        public Guid ApprovalHeaderId { get; set; }
        public Guid ApprovalEvidenceId { get; set; }
        public int ApprovalEvidenceStatusId { get; set; }
        public string Note { get; set; } = null!;
        public int SortId { get; set; } = 0;

        public IList<ApprovalEvidenceStatusChangeDto> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChangeDto>();

        public IList<ApprovalRequiredAuthDto> ApprovalRequiredAuths { get; } = new List<ApprovalRequiredAuthDto>();

        public ApprovalTypeDto ApprovalType { get; set; } = null!;

        public JobCardApprovalHeaderDto? JobCardApprovalHeader { get; set; }

        public IList<StockTakeApprovalDto> StockTakeApprovals { get; } = new List<StockTakeApprovalDto>();

        public StockTicketApprovalHeaderDto? StockTicketApprovalHeader { get; set; }

        public WarehouseDto? Warehouse { get; set; }
    }
    public class ApprovalHeaderDto : BaseDtoType<ApprovalHeaderDto, ApprovalHeader>
    {
        public Guid? WarehouseId { get; set; }
        public int ApprovalTypeId { get; set; }
        public string? Description { get; set; }

        public IList<ApprovalEvidenceStatusChangeDto> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChangeDto>();

        public IList<ApprovalRequiredAuthDto> ApprovalRequiredAuths { get; } = new List<ApprovalRequiredAuthDto>();

        public ApprovalTypeDto ApprovalType { get; set; } = null!;

        public JobCardApprovalHeaderDto? JobCardApprovalHeader { get; set; }

        public IList<StockTakeApprovalDto> StockTakeApprovals { get; } = new List<StockTakeApprovalDto>();

        public StockTicketApprovalHeaderDto? StockTicketApprovalHeader { get; set; }

        public WareHouse? Warehouse { get; set; }
    }
    public class ApprovalRequiredAuthDto : BaseDtoType<ApprovalRequiredAuthDto, ApprovalRequiredAuth>
    {
        public Guid ApprovalHeaderId { get; set; }
        public Guid PersonId { get; set; }
        public int Weight { get; set; }
        public ApprovalHeaderDto ApprovalHeader { get; set; } = null!;

        public PersonDto Person { get; set; } = null!;
    }
    public class ApprovalTypeDto : BaseDtoReferenceType<ApprovalTypeDto, ApprovalType>
    {
        public List<ApprovalHeaderDto> ApprovalHeaders { get; } = new List<ApprovalHeaderDto>();
    }
}
