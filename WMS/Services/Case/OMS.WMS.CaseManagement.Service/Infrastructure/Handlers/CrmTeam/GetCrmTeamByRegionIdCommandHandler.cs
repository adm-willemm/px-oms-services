using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmTeam;

public class GetCrmTeamByRegionIdCommandHandler : IRequestHandler<GetCrmTeamByRegionIdQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmTeamByRegionIdCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetCrmTeamByRegionIdQuery command, CancellationToken cancellationToken)
    {
        var crmTeam = await _getQuery.GetAllAsync<CrmTeamOutputModel>(
            CaseQueryConstants.GetCrmTeamByRegionId,
            new
            {
                command.RegionId
            });
        return OMSResponse.CustomExistsResponse(crmTeam.ToList());
    }
}

