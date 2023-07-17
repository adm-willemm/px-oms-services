using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmAddOns;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCrmServiceTypesCommandHandler : IRequestHandler<GetAllCrmServiceTypesCommand, List<CrmServiceTypesOutputModel>>
{
    private readonly IGetQuery _getQuery;

    public GetCrmServiceTypesCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery;
    }

    public async Task<List<CrmServiceTypesOutputModel?>> Handle(GetAllCrmServiceTypesCommand command, CancellationToken cancellationToken)
    {
        return (await _getQuery.GetAllAsync
            <CrmServiceTypesOutputModel>(CaseQueries.GetAllCrmServiceTypes)).ToList();


    }
}

