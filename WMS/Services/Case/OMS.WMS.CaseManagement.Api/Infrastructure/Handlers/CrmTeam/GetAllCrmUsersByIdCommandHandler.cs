using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetAllCrmUsersByIdCommandHandler : IRequestHandler<GetAllCrmUsersByCompanyIdCommand, OMSResponse>
{
    private readonly IGetQuery _getQuery; 

    public GetAllCrmUsersByIdCommandHandler( 
                        IGetQuery getQuery)
    {
        _getQuery = getQuery; 
    } 

    public async Task<OMSResponse> Handle(GetAllCrmUsersByCompanyIdCommand command, CancellationToken cancellationToken)
    {
        var crmUsers = await _getQuery.GetAllAsync<CrmUsersOutputModel>(
        CaseQueries.GetAllCrmUsersByCompanyId, new
        {
            command.CompanyId
        });
        return OMSResponse.CustomExistsResponse(crmUsers.ToList()); 
    }
}

