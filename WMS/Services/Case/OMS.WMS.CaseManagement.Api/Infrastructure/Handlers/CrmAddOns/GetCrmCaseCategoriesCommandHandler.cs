using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmAddOns;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCrmCaseCategoriesCommandHandler : IRequestHandler<GetAllCrmCaseCategoriesCommand, List<CrmCaseCategoriesOutputModel?>>
{
    private readonly IGetQuery _getQuery;

    public GetCrmCaseCategoriesCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery; 
    }

    public async Task<List<CrmCaseCategoriesOutputModel?>> Handle(GetAllCrmCaseCategoriesCommand command, CancellationToken cancellationToken)
    {
        return (await _getQuery.GetAllAsync
            <CrmCaseCategoriesOutputModel?>(CaseQueries.GetAllCrmRequestTypes)).ToList();


    }
}


