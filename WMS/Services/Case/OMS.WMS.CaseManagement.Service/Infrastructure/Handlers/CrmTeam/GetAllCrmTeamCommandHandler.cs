using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmTeam;

public class GetAllCrmTeamCommandHandler : IRequestHandler<GetAllCrmTeamQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetAllCrmTeamCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetAllCrmTeamQuery command, CancellationToken cancellationToken)
    {
        var crmTeam = await _getQuery.GetAllAsync<CrmTeamOutputModel>(
            CaseQueryConstants.GetAllCrmTeam); ;
        return OMSResponse.CustomExistsResponse(crmTeam.ToList());
    }
}

