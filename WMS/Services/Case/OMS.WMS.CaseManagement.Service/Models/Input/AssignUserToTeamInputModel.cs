namespace OMS.WMS.CaseManagement.Service.Models.Input
{
    public record AssignUserToTeamInputModel
    {
        public Guid CRMTeamId { get; set; }
        public Guid PersonId { get; set; }
    }

    public record RemoveUserFromTeamInputModel
    {
        public Guid CRMTeamId { get; set; }
        public Guid PersonId { get; set; }
    }
}
