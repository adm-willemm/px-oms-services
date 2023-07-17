using BuildingBlocks.Infrastructure.ExtensionsManager;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmAddOns;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class GetCrmCaseStatusesCommandHandler : IRequestHandler<GetAllCrmCaseStatusesCommand, List<CrmCaseStatusesOutputModel?>>
{
    private readonly IGetQuery _getQuery;

    public GetCrmCaseStatusesCommandHandler(
                        IGetQuery getQuery) 
    {
        _getQuery = getQuery;  
    }

    public async Task<List<CrmCaseStatusesOutputModel?>> Handle(GetAllCrmCaseStatusesCommand command, CancellationToken cancellationToken)
    {
        return (await _getQuery.GetAllAsync 
            <CrmCaseStatusesOutputModel?>(CaseQueries.GetAllCrmCaseStatuses)).ToList();


    }
}


