using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmAddOns;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCrmRequestTypesCommandHandler : IRequestHandler<GetAllCrmRequestTypesCommand, List<CrmRequestTypesOutputModel?>>
{
    private readonly IGetQuery _getQuery;

    public GetCrmRequestTypesCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<List<CrmRequestTypesOutputModel?>> Handle(GetAllCrmRequestTypesCommand command, CancellationToken cancellationToken)
    {
        return (await _getQuery.GetAllAsync
            <CrmRequestTypesOutputModel?>(CaseQueries.GetAllCrmRequestTypes)).ToList();


    }
}


