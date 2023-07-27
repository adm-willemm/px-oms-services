using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCaseOverviewByIdCommandHandler : IRequestHandler<GetCaseOverviewByIdQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCaseOverviewByIdCommandHandler( 
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    } 

    public async Task<OMSResponse> Handle(GetCaseOverviewByIdQuery command, CancellationToken cancellationToken)
    {
        var data = await _getQuery.GetAsync<CrmCaseOverviewOutputModel>( 
            CaseQueryConstants.GetCrmCaseOverviewById, new
            {
                command.CaseId
            });
        return OMSResponse.CustomExistsResponse(data);
    }
}

