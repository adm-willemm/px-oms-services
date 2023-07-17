using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCrmTeamByRegionIdCommandHandler : IRequestHandler<GetCrmTeamByRegionIdCommand, List<CrmTeamOutputModel>?>
{
    private readonly IGetQuery _getQuery;
     
    public GetCrmTeamByRegionIdCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<List<CrmTeamOutputModel>?> Handle(GetCrmTeamByRegionIdCommand command, CancellationToken cancellationToken)
    {
        var crmTeam = await _getQuery.GetAllAsync<CrmTeamOutputModel>(
            CaseQueries.GetCrmTeamByRegionId ,
            new
            {
                command.RegionId 
            });
        return crmTeam.ToList();
    }
}

