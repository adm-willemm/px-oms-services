using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class AssignCaseCommandHandler : IRequestHandler<AssignCaseCommand, OMSResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public AssignCaseCommandHandler(ICreateUpdateQuery createUpdateQuery)
    { 
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<OMSResponse> Handle(AssignCaseCommand command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateOrUpdateAsyncWithResult(CaseQueryConstants.AssignCase,
            command.AssignCaseInputModel);
        return OMSResponse.UpdateResponse(operation); 
    }
}

