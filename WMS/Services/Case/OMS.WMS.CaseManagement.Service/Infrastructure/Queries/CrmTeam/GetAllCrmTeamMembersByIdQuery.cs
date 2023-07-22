namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmTeam;

public class GetAllCrmTeamMembersQuery : IRequest<OMSResponse>
{
    public Guid TeamId { get; set; }
    public GetAllCrmTeamMembersQuery(Guid teamId)
    {
        TeamId = teamId;
    }
}
