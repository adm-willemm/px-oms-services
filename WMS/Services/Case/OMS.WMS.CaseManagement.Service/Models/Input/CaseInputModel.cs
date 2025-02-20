using BuildingBlocks.Domain.Models;

namespace OMS.WMS.CaseManagement.Service.Models.Input
{

    public record CreateCaseInputModel : BaseInputModel
    {
        public int? CaseTypeId { get; set; }
        public int? CasePriorityId { get; set; }
        public int? CaseServiceTypeId { get; set; }
        public int? CaseRequestTypeId { get; set; }
        public int? CaseCategoryId { get; set; }
        public int? CaseProblemTypeId { get; set; }
        public string? CaseProblemTypeOther { get; set; }

        public string? CRMCaseRequestTypeOther { get; set; }
        public int? CaseProblemReasonId { get; set; }
        public string? CaseProblemReasonOther { get; set; }
        public int? CaseResolutionTypeId { get; set; } = null!;
        public string? CaseResolutionTypeOther { get; set; } = null!;
        public int? CRMCaseSourceId { get; set; }

        public int? CRMCaseChannelId { get; set; }

        public int? CRMCaseReporterTypeId { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid? CompanyContactPersonId { get; set; }
        public Guid? CompanyAddressId { get; set; }
        public string? CustReferenceNo { get; set; }
        public string? Description { get; set; }
        public string? ProblemDetail { get; set; }
        public Guid? ReferenceCRMCaseId { get; set; }
        public string? ReferenceNo { get => CharacterGenHelper.GenerateNextReferenceNo().Result; } //To be generated
        public Guid? AssignedTeamId { get; set; }
        public Guid? AssignedPersonId { get; set; }        

        //Defaulted Values
        public int CurrentStatusId { get => 1; }
        public int CRMCaseStatusId { get => 1; }
        public bool IsDeleted { get => false; }
        public bool IsActive { get => true; }
        public double MTTRES { get => 0; }
        public double MTTRSLV { get => 0; }
        public double MTTCLS { get => 0; }
        public double MTTVRFY { get => 0; }
        public string? CustomerFullName { get; set; } = null!;

        public string? CustomerContactNumber { get; set; } = null!;

        public string? PlayerFullName { get; set; }

        public string? PlayerMSISDNNo { get; set; }

        public string? ReportedByFullName { get; set; }

        public string? ReportedByContactNumber { get; set; }

        public Guid? RegionId { get; set; }
        public bool IsCallCenterCRMCase { get; set; }

        public bool IsResolved { get; set; }

        public string? CompanyContactPersonOther { get; set; }
    }

    public record UpdateCaseInputModel : BaseInputModel
    {
        public Guid CaseId { get; set; }
        public int? CaseStatusId { get; set; }
        public int? CaseTypeId { get; set; }
        public int? CasePriorityId { get; set; }
        public int? CaseServiceTypeId { get; set; }
        public int? CaseRequestTypeId { get; set; }
        public int? CaseCategoryId { get; set; }
        public int? CaseProblemTypeId { get; set; }
        public string? CaseProblemTypeOther { get; set; }
        public int? CaseProblemReasonId { get; set; }
        public string? CaseProblemReasonOther { get; set; }
        public int? CaseResolutionTypeId { get; set; }
        public string? CaseResolutionTypeOther { get; set; }
        public string? CRMCaseRequestTypeOther { get; set; }
        public int? CRMCaseSourceId { get; set; }

        public int? CRMCaseChannelId { get; set; }

        public int? CRMCaseReporterTypeId { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid? CompanyContactPersonId { get; set; }
        public Guid? CompanyAddressId { get; set; }
        public string? CustReferenceNo { get; set; }
        public string? Description { get; set; }
        public string? ProblemDetail { get; set; }
        public Guid? ReferenceCRMCaseId { get; set; }
        public Guid? AssignedTeamId { get; set; }
        public Guid? AssignedPersonId { get; set; }
        public virtual CRMCaseSourceDto? CRMCaseSource { get; set; } = null;
        public virtual CRMCaseChannelDto? CRMCaseChannel { get; set; } = null;
        public virtual CRMCaseReporterType? CRMCaseReporterType { get; set; } = null;
        public virtual Company? Company { get; set; } = null;

        public virtual Address? CompanyAddress { get; set; } = null;

        public virtual Person? CompanyContactPerson { get; set; } = null;

        public string? CustomerFullName { get; set; } = null!;

        public string? CustomerContactNumber { get; set; } = null!;

        public string? PlayerFullName { get; set; }

        public string? PlayerMSISDNNo { get; set; }

        public string? ReportedByFullName { get; set; }

        public string? ReportedByContactNumber { get; set; }

        public Guid? RegionId { get; set; }

        public bool IsCallCenterCRMCase { get; set; }

        public bool IsResolved { get; set; }

        public string? CompanyContactPersonOther { get; set; }
    }

    public record DeleteCaseInputModel : BaseInputModel
    {
        public Guid CaseId { get; set; }
    }
}
