namespace OMS.WMS.CaseManagement.Api.Infrastructure.Models.Responses
{
    public record CrmUsersOutputModel
    {
        public Guid? PersonId { get; set; } 
        public Guid? CompanyId { get; set; }
        public string? FirstName { get; set; }
        public string? Surname { get; set; }
        public string? OtherName { get; set; }
        public string? Gender { get; set; }
        public string? Title { get; set; }
        public string? Designation { get; set; }
        public string? EmployeeNumber { get; set; }
        public string? IDNumber { get; set; }
        public string? Department { get; set; }
    }
}
