using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmTeam;

public class GetAllCrmTeamMembersByIdCommandHandler : IRequestHandler<GetAllCrmTeamMembersQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetAllCrmTeamMembersByIdCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetAllCrmTeamMembersQuery command, CancellationToken cancellationToken)
    {
        var crmTeam = await _getQuery.GetAllAsync<CrmTeamMembersOutputModel>(
            CaseQueryConstants.GetAllCrmTeamMembersByTeamId, new
            {
                command.TeamId
            });
        return OMSResponse.CustomExistsResponse(crmTeam.ToList());
    }
}

