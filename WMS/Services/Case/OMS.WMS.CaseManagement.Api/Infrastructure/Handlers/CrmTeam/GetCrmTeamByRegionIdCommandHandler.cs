using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCrmTeamByRegionIdCommandHandler : IRequestHandler<GetCrmTeamByRegionIdCommand, OMSResponse>
{
    private readonly IGetQuery _getQuery;
     
    public GetCrmTeamByRegionIdCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetCrmTeamByRegionIdCommand command, CancellationToken cancellationToken)
    {
        var crmTeam = await _getQuery.GetAllAsync<CrmTeamOutputModel>(
            CaseQueries.GetCrmTeamByRegionId ,
            new
            {
                command.RegionId 
            });
        return OMSResponse.CustomExistsResponse(crmTeam.ToList());
    }
}

