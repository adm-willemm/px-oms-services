namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class DeleteCaseCommandHandler : IRequestHandler<DeleteCaseCommand, OMSResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public DeleteCaseCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {  
        _createUpdateQuery = createUpdateQuery; 
    }
     
    public async Task<OMSResponse> Handle(DeleteCaseCommand command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateOrUpdateAsyncWithResult(CaseQueryConstants.DeleteCase,
            command.DeleteCaseInput);
        return OMSResponse.DeleteResponse(operation);  
    } 
}

