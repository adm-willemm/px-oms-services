using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmServiceTypesCommandHandler : IRequestHandler<GetAllCrmServiceTypesQuery, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmServiceTypesCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<OMSResponse> Handle(GetAllCrmServiceTypesQuery command, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _getQuery.GetAllAsync
            <CrmServiceTypesOutputModel>(CaseQueryConstants.GetAllCrmServiceTypes)).ToList());


    }
}

