using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class AddCaseNoteCommandHandler : IRequestHandler<AddCaseNoteCommand, OMSResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;
     
    public AddCaseNoteCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<OMSResponse> Handle(AddCaseNoteCommand command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateOrUpdateAsyncWithResult(CaseQueryConstants.AddCaseNote,
            command.AddCaseNoteInputModel);

        return OMSResponse.CreateResponse(operation);
    }
}

