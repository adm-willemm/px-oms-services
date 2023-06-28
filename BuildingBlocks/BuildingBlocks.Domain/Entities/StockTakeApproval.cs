using BuildingBlocks.Domain.Entities.ApprovalEntities;
using BuildingBlocks.Domain.Entities.InventoryEntities;

namespace BuildingBlocks.Domain.Entities;

public partial class StockTakeApproval
{
    public Guid ApprovalHeaderId { get; set; }

    public Guid ApprovalEvidenceId { get; set; }

    public Guid StockTakeId { get; set; }

    public virtual ApprovalEvidence ApprovalEvidence { get; set; } = null!;

    public virtual ApprovalHeader ApprovalHeader { get; set; } = null!;

    public virtual StockTake StockTake { get; set; } = null!;
}
