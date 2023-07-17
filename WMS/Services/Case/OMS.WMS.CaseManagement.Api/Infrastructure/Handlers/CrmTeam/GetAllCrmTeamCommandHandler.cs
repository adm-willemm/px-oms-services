using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetAllCrmTeamCommandHandler : IRequestHandler<GetAllCrmTeamCommand, List<CrmTeamOutputModel>>
{
    private readonly IGetQuery _getQuery;
     
    public GetAllCrmTeamCommandHandler( 
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    } 

    public async Task<List<CrmTeamOutputModel>> Handle(GetAllCrmTeamCommand command, CancellationToken cancellationToken)
    {
        var crmTeam = await _getQuery.GetAllAsync<CrmTeamOutputModel>(
            CaseQueries.GetAllCrmTeam); ;
        return crmTeam.ToList();
    }
}

