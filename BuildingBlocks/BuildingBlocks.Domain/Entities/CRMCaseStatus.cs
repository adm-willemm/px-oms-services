namespace BuildingBlocks.Domain.Entities;

public partial class CRMCaseStatus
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

    public virtual ICollection<CRMCaseStatusChange> CRMCaseStatusChanges { get; set; } = new List<CRMCaseStatusChange>();

    public virtual ICollection<CRMCase> CRMCases { get; set; } = new List<CRMCase>();
}
