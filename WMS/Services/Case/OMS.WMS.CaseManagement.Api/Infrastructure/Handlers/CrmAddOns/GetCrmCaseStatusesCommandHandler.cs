using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmAddOns;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCrmCaseStatusesCommandHandler : IRequestHandler<GetAllCrmCaseStatusesCommand, OMSResponse>
{
    private readonly IGetQuery _getQuery;

    public GetCrmCaseStatusesCommandHandler(
                        IGetQuery getQuery) 
    {
        _getQuery = getQuery;  
    }

    public async Task<OMSResponse> Handle(GetAllCrmCaseStatusesCommand command, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _getQuery.GetAllAsync 
            <CrmCaseStatusesOutputModel?>(CaseQueries.GetAllCrmCaseStatuses)).ToList());


    }
}


