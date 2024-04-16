namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmTeam;

public class GetCRMTeamMembersByTeamIdQuery : IRequest<OMSResponse>
{
    public Guid TeamId { get; }

    public GetCRMTeamMembersByTeamIdQuery(Guid Id)
    {
        TeamId = Id;
    }
}
