namespace OMS.WMS.CaseManagement.Service.Models.Output
{
    public record CrmTeamOutputModel
    {
        public Guid Id { get; set; }
        public string Description { get; set; } = null!;

        public string? Email { get; set; }

    }
}
