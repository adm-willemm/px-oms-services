using Newtonsoft.Json;

namespace OMS.WMS.CaseManagement.Service.Models.Responses
{
    public record CrmPersonsOutputPaginatedData : PageDetails 
    {
        public int TotalPersons { get; set; } = 0;

        [JsonProperty(Order = 2)]
        public List<CrmPersonsOutputModel>? CrmPersonsData { get; set; } 
    }

    public record CrmPersonsOutputModel 
    {
        public Guid? PersonId { get; set; }
        public int? TitleId { get; set; }
        public string? Title { get; set; }
        public int? GenderId { get; set; }
        public string? Gender { get; set; }
        public int? DesignationId { get; set; }
        public string? Designation { get; set; }
        public string? FirstName { get; set; }
        public string? Surname { get; set; }
        public string? OtherName { get; set; }
        public DateTime? DOB { get; set; }
        public string? IDNumber { get; set; }
        public string? PassportNumber { get; set; }
        public string? EmployeeNumber { get; set; }
        public string? Department { get; set; }
    }
}
