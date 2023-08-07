namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class UpdateCaseNoteCommandHandler : IRequestHandler<UpdateCaseNoteCommand, OMSResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;
     
    public UpdateCaseNoteCommandHandler(ICreateUpdateQuery createUpdateQuery)
    { 
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<OMSResponse> Handle(UpdateCaseNoteCommand command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateOrUpdateAsyncWithResult(CaseQueryConstants.UpdateCaseNote,
            command.UpdateCaseNoteInputModel);
        return OMSResponse.UpdateResponse(operation);
    } 
}

