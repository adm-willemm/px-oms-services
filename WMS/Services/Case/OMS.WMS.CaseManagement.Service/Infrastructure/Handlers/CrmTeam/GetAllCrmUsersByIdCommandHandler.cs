using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmTeam;

public class GetAllCrmUsersByIdCommandHandler : IRequestHandler<GetAllCrmUsersByCompanyIdQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetAllCrmUsersByIdCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetAllCrmUsersByCompanyIdQuery command, CancellationToken cancellationToken)
    {
        var crmUsers = await _getQuery.GetAllAsync<CrmUsersOutputModel>(
        CaseQueryConstants.GetAllCrmUsersByCompanyId, new
        {
            command.CompanyId
        });
        return OMSResponse.CustomExistsResponse(crmUsers.ToList());
    }
}

