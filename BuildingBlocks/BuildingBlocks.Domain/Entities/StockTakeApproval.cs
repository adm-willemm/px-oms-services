using BuildingBlocks.Domain.Entities.ApprovalEntities;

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
