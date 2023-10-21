using System.Text.Json;
using System.Text.Json.Serialization;

namespace OMS.WMS.UserProfile.Service.Models.Output
{
    public record PersonsOutputPaginatedData : PageDetails
    {
        public int TotalPersons { get; set; } = 0;

        [JsonPropertyOrder(2)]
        public List<PersonsOutputModel>? PersonsData { get; set; }
    }

    public record PersonsOutputModel 
    {
        public Guid Id { get; set; }
        public Guid CompanyId { get; set; }

        public int? UserProfileId { get; set; }

        public int TitleId { get; set; }

        public int GenderId { get; set; }

        public int DesignationId { get; set; }

        public string? FirstName { get; set; }

        public string? Surname { get; set; }

        public string? OtherName { get; set; }

        public DateTime? DOB { get; set; }

        public string? IDNumber { get; set; }

        public string? PassportNumber { get; set; }

        public string? EmployeeNumber { get; set; }

        public string? Department { get; set; }

        public CrmDesignation? Designation { get; set; }

        public CrmGender? Gender { get; set; }

        public CrmTitle? Title { get; set; }

        public CrmUserProfile? UserProfile { get; set; }
    }

    public record CrmDesignation : BaseOutputModel
    {
    }

    public record CrmGender : BaseOutputModel
    {
    }
    public record CrmTitle : BaseOutputModel
    {
    }
    public record CrmUserProfile : BaseOutputModel
    {
    }
}
