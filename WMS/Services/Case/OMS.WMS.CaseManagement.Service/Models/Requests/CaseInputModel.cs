namespace OMS.WMS.CaseManagement.Service.Models.Requests
{
    public abstract record CaseInputModel : BaseInputModel
    {
        public int CaseTypeId { get; set; }
        public int CasePriorityId { get; set; }
        public int CaseAreaId { get; set; }
        public int CaseSourceId { get; set; }
        public int CaseProblemTypeId { get; set; }
        public string? CaseProblemTypeOther { get; set; }
        public int CaseSolutionTypeId { get; set; }
        public string? CaseSolutionTypeOther { get; set; }
        public Guid CompanyId { get; set; }
        public Guid CompanyContactPersonId { get; set; }
        public Guid CompanyAddressId { get; set; }
        public string? CustReferenceNo { get; set; }
        public string? Description { get; set; }
        public string? ProblemDetail { get; set; }
        public Guid? CrmTeamId { get; set; }
        public Guid? CrmUserId { get; set; } 
        public Guid? FileReferenceToken { get; set; }

    }
     
    public record CreateCaseInputModel : CaseInputModel
    {
    }

    public record UpdateCaseInputModel : CaseInputModel
    {
        public Guid CaseId { get; set; }
    }
}
