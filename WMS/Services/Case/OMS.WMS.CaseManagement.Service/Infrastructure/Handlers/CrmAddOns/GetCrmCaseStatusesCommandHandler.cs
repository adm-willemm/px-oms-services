using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseStatusesCommandHandler : IRequestHandler<GetAllCrmCaseStatusesQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmCaseStatusesCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetAllCrmCaseStatusesQuery command, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _getQuery.GetAllAsync
            <CrmCaseStatusesOutputModel?>(CaseQueryConstants.GetAllCrmCaseStatuses)).ToList());


    }
}


