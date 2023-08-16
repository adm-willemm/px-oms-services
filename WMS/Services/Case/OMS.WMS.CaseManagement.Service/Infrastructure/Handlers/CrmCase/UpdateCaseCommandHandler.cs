namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class UpdateCaseCommandHandler : IRequestHandler<UpdateCaseCommand, OMSResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public UpdateCaseCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<OMSResponse> Handle(UpdateCaseCommand command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateOrUpdateAsyncWithResult(CaseQueryConstants.UpdateCRMCase,
            command.UpdateCaseInputModel);

        return OMSResponse.UpdateResponse(operation);
    }
}

