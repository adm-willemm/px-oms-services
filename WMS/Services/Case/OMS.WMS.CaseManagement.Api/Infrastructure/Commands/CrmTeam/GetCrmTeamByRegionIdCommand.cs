namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class GetCrmTeamByRegionIdCommand : IRequest<List<CrmTeamOutputModel>>
{
    public Guid RegionId { get; } 

    public GetCrmTeamByRegionIdCommand(Guid caseId)
    {
        RegionId = caseId;
    }
}
