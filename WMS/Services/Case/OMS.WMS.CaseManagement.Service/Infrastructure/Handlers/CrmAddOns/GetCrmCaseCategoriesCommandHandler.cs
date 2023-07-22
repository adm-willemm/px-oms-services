using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseCategoriesCommandHandler : IRequestHandler<GetAllCrmCaseCategoriesQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmCaseCategoriesCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetAllCrmCaseCategoriesQuery command, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(
            (await _getQuery.GetAllAsync
            <CrmCaseCategoriesOutputModel?>(CaseQueryConstants.GetAllCrmRequestTypes)).ToList());
    }
}


