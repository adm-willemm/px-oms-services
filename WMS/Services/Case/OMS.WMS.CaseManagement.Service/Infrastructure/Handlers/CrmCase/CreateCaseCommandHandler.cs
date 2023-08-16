namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class CreateCaseCommandHandler : IRequestHandler<CreateCaseCommand, OMSResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public CreateCaseCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<OMSResponse> Handle(CreateCaseCommand command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateOrUpdateAsyncWithResult(CaseQueryConstants.CreateCRMCase,
            command.CreateCaseInputModel);

        return OMSResponse.CreateResponse(operation);
    }
}

