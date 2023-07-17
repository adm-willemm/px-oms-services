using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmAddOns;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCrmCaseCategoriesCommandHandler : IRequestHandler<GetAllCrmCaseCategoriesCommand, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmCaseCategoriesCommandHandler(
                        IGetQuery getQuery)
    {
        _getQuery = getQuery; 
    }

    public async Task<OMSResponse> Handle(GetAllCrmCaseCategoriesCommand command, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse(
            (await _getQuery.GetAllAsync
            <CrmCaseCategoriesOutputModel?>(CaseQueries.GetAllCrmRequestTypes)).ToList());
    }
}


