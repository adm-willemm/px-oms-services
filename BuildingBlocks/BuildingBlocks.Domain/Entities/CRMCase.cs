namespace BuildingBlocks.Domain.Entities;

public partial class CRMCase
{
    public Guid Id { get; set; }

    public int CRMCaseTypeId { get; set; }

    public int CRMCaseStatusId { get; set; }

    public int CRMCasePriorityId { get; set; }

    public int CRMCaseAreaId { get; set; }

    public int CRMCaseSourceId { get; set; }

    public int CRMCaseProblemTypeId { get; set; }

    public string? CRMCaseProblemTypeOther { get; set; }

    public int CRMCaseSolutionTypeId { get; set; }

    public string? CRMCaseSolutionTypeOther { get; set; }

    public int CRMCaseWorkflowStateId { get; set; }

    public Guid? CompanyId { get; set; }

    public Guid? CompanyContactPersonId { get; set; }

    public Guid? CompanyAddressId { get; set; }

    public string ReferenceNo { get; set; } = null!;

    public string CustReferenceNo { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string? ProblemDetail { get; set; }

    public Guid? ReferenceCRMCaseId { get; set; }

    public int CurrentStatusId { get; set; }

    public double MTTRES { get; set; }

    public double MTTRSLV { get; set; }

    public double MTTCLS { get; set; }

    public double MTTVRFY { get; set; }

    public bool IsDeleted { get; set; }

    public bool IsActive { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset? Modified { get; set; }

    public Guid? ModifiedBy { get; set; }

    public virtual CRMCaseArea CRMCaseArea { get; set; } = null!;

    public virtual CRMCaseAssignedToTeam? CRMCaseAssignedToTeam { get; set; }

    public virtual CRMCaseAssignedToUser? CRMCaseAssignedToUser { get; set; }

    public virtual ICollection<CRMCaseDocument> CRMCaseDocuments { get; } = new List<CRMCaseDocument>();

    public virtual ICollection<CRMCaseNote> CRMCaseNotes { get; } = new List<CRMCaseNote>();

    public virtual CRMCasePriority CRMCasePriority { get; set; } = null!;

    public virtual CRMCaseProblemType CRMCaseProblemType { get; set; } = null!;

    public virtual CRMCaseSolutionType CRMCaseSolutionType { get; set; } = null!;

    public virtual CRMCaseSource CRMCaseSource { get; set; } = null!;

    public virtual CRMCaseStatus CRMCaseStatus { get; set; } = null!;

    public virtual ICollection<CRMCaseStatusChange> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChange>();

    public virtual CRMCaseType CRMCaseType { get; set; } = null!;

    public virtual CRMCaseWorkflowState CRMCaseWorkflowState { get; set; } = null!;

    public virtual Company? Company { get; set; }

    public virtual Address? CompanyAddress { get; set; }

    public virtual Person? CompanyContactPerson { get; set; }

    public virtual ICollection<JobCard> JobCards { get; } = new List<JobCard>();
}
