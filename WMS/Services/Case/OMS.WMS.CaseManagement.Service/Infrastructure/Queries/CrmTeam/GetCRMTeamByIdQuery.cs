namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmTeam;

public class GetCRMTeamByIdQuery : IRequest<OMSResponse>
{
    public Guid TeamId { get; }

    public GetCRMTeamByIdQuery(Guid Id)
    {
        TeamId = Id;
    }
}
