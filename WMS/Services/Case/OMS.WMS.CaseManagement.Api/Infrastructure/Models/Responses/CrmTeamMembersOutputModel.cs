namespace OMS.WMS.CaseManagement.Api.Infrastructure.Models.Responses
{
    public record CrmTeamMembersOutputModel 
    {
        public Guid CrmTeamId { get; set; }
        public Guid? UserId { get; set; } = null;
        public string? UserName { get; set; } = null;
        public string? Department { get; set; } = null;
        public string? IDNumber { get; set; } = null;
        public string? EmployeeNumber { get; set; } = null;
        public int? GenderId { get; set; } = null; 
    }
}
