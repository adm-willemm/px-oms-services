using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetAllCrmTeamMembersByIdCommandHandler : IRequestHandler<GetAllCrmTeamMembersCommand, OMSResponse>
{
    private readonly IGetQuery _getQuery;
       
    public GetAllCrmTeamMembersByIdCommandHandler(  
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }  

    public async Task<OMSResponse> Handle(GetAllCrmTeamMembersCommand command, CancellationToken cancellationToken)
    {
        var crmTeam = await _getQuery.GetAllAsync<CrmTeamMembersOutputModel>(
            CaseQueries.GetAllCrmTeamMembersByTeamId, new
            {
                command.TeamId
            }); ;
        return OMSResponse.CustomExistsResponse(crmTeam.ToList());
    } 
}

