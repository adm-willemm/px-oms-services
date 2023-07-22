using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class UpdateCaseDetailsCommandHandler : IRequestHandler<UpdateCaseDetailsCommand, OMSResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public UpdateCaseDetailsCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<OMSResponse> Handle(UpdateCaseDetailsCommand command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateOrUpdateAsyncWithResult(CaseQueryConstants.UpdateCRMCaseDetails,
            command.UpdateCaseDetailsInputModel);

        return OMSResponse.UpdateResponse(operation);
    }
}

