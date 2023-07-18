using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetAllCrmTeamCommandHandler : IRequestHandler<GetAllCrmTeamCommand, OMSResponse>
{
    private readonly IGetQuery _getQuery;
     
    public GetAllCrmTeamCommandHandler( 
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    } 

    public async Task<OMSResponse> Handle(GetAllCrmTeamCommand command, CancellationToken cancellationToken)
    {
        var crmTeam = await _getQuery.GetAllAsync<CrmTeamOutputModel>(
            CaseQueries.GetAllCrmTeam); ;
        return OMSResponse.CustomExistsResponse(crmTeam.ToList());
    }
}

