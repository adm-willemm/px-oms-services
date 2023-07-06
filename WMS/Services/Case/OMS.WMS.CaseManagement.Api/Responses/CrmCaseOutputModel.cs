using BuildingBlocks.Domain.Entities;

namespace OMS.WMS.CaseManagement.Api.Responses
{
    public record CrmCaseOutputModel  
    {
        public Guid Id { get; set; }

        public int CRMServiceTypeId { get; set; }

        public int CRMRequestTypeId { get; set; }

        public int? CRMCaseCategoryId { get; set; }

        public int? CRMServiceCaseItemId { get; set; }

        public int CRMCaseStatusId { get; set; }

        public Guid? CompanyId { get; set; }

        public string ReferenceNo { get; set; } = null!;

        public string Description { get; set; } = null!;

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

        public CRMCaseAssignedToTeam? CRMCaseAssignedToTeam { get; set; }

        public CRMCaseAssignedToUser? CRMCaseAssignedToUser { get; set; }

        public CRMCaseCategory? CRMCaseCategory { get; set; }

        public ICollection<CRMCaseDocument> CRMCaseDocuments { get; } = new List<CRMCaseDocument>();

        public ICollection<CRMCaseNote> CRMCaseNotes { get; } = new List<CRMCaseNote>();

        public CRMCaseStatus CRMCaseStatus { get; set; } = null!;

        public ICollection<CRMCaseStatusChange> CRMCaseStatusChanges { get; } = new List<CRMCaseStatusChange>();

        public CRMRequestType CRMRequestType { get; set; } = null!;

        public CRMServiceCaseItem? CRMServiceCaseItem { get; set; }

        public CRMServiceType CRMServiceType { get; set; } = null!;

        public Company? Company { get; set; }

        public ICollection<JobCard> JobCards { get; } = new List<JobCard>();
    }
}
