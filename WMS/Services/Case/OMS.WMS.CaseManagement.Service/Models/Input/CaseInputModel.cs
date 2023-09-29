namespace OMS.WMS.CaseManagement.Service.Models.Input
{

    public record CreateCaseInputModel : BaseInputModel
    {
        public int CaseTypeId { get; set; }
        public int CasePriorityId { get; set; }
        public int CaseServiceTypeId { get; set; }
        public int CaseRequestTypeId { get; set; }
        public int CaseCategoryId { get; set; }
        public int CaseProblemTypeId { get; set; }
        public string? CaseProblemTypeOther { get; set; }
        public int CaseProblemReasonId { get; set; }
        public string? CaseProblemReasonOther { get; set; }
        public int CaseResolutionTypeId { get; set; }
        public string? CaseResolutionTypeOther { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid? CompanyContactPersonId { get; set; }
        public Guid? CompanyAddressId { get; set; }
        public string CustReferenceNo { get; set; } = null!;
        public string? Description { get; set; }
        public string? ProblemDetail { get; set; }
        public Guid? ReferenceCRMCaseId { get; set; }
        public string? ReferenceNo { get; set; } //To be generated

        //Defaulted Values
        public int CurrentStatusId { get => 0; }
        public int CRMCaseStatusId { get => 0; } 
        public bool IsDeleted { get => false; }
        public bool IsActive { get => false; }
        public double MTTRES { get => 0; }
        public double MTTRSLV { get => 0; }
        public double MTTCLS { get => 0; }
        public double MTTVRFY { get => 0; }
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
        public int CaseProblemReasonId { get; set; }
        public string? CaseProblemReasonOther { get; set; }
        public int? CaseResolutionTypeId { get; set; }
        public string? CaseResolutionTypeOther { get; set; }
        public Guid? CompanyId { get; set; }
        public Guid? CompanyContactPersonId { get; set; }
        public Guid? CompanyAddressId { get; set; }
        public string? CustReferenceNo { get; set; }
        public string? Description { get; set; }
        public string? ProblemDetail { get; set; }
        public Guid? ReferenceCRMCaseId { get; set; }
    }
}
