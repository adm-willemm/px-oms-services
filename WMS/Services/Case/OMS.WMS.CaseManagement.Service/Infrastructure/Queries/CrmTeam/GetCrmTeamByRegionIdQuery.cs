namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmTeam;

public class GetCrmTeamByRegionIdQuery : IRequest<OMSResponse>
{
    public Guid RegionId { get; }

    public GetCrmTeamByRegionIdQuery(Guid regionId)
    {
        RegionId = regionId;
    }
}
