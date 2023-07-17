namespace OMS.WMS.CaseManagement.Api.Infrastructure.Models.Responses
{
    public record CrmTeamOutputModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = null!;

    }
}
