using BuildingBlocks.Domain.Entities.StockTicketEntities;
using BuildingBlocks.Domain.Entities.WareHouseEntities;

namespace BuildingBlocks.Domain.Entities.ApprovalEntities;

public partial class ApprovalHeader
{
    public Guid Id { get; set; }

    public Guid? WarehouseId { get; set; }

    public int ApprovalTypeId { get; set; }

    public string? Description { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual ICollection<ApprovalEvidenceStatusChange> ApprovalEvidenceStatusChanges { get; } = new List<ApprovalEvidenceStatusChange>();

    public virtual ICollection<ApprovalRequiredAuth> ApprovalRequiredAuths { get; } = new List<ApprovalRequiredAuth>();

    public virtual ApprovalType ApprovalType { get; set; } = null!;

    public virtual JobCardApprovalHeader? JobCardApprovalHeader { get; set; }

    public virtual ICollection<StockTakeApproval> StockTakeApprovals { get; } = new List<StockTakeApproval>();

    public virtual StockTicketApprovalHeader? StockTicketApprovalHeader { get; set; }

    public virtual WareHouse? Warehouse { get; set; }
}
