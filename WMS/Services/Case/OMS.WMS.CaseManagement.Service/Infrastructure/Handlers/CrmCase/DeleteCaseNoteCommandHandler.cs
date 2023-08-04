namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class DeleteCaseNoteCommandHandler : IRequestHandler<DeleteCaseNoteCommand, OMSResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public DeleteCaseNoteCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {  
        _createUpdateQuery = createUpdateQuery; 
    }

    public async Task<OMSResponse> Handle(DeleteCaseNoteCommand command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateOrUpdateAsyncWithResult(CaseQueryConstants.DeleteCaseNote,
            command.DeleteCaseNoteInput);
        return OMSResponse.UpdateResponse(operation);  
    }
}

