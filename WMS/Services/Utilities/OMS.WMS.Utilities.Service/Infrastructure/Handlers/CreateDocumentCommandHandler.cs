namespace OMS.WMS.Utilities.Service.Infrastructure.Handlers;

public class CreateDocumentCommandHandler : IRequestHandler<CreateDocumentCommand, SpResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public CreateDocumentCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<SpResponse> Handle(CreateDocumentCommand command, CancellationToken cancellationToken)
    {
        return await _createUpdateQuery.CreateOrUpdateAsyncWithResult(UtilitiesQueries.CreateDocument, command.CreateDocumentInputModel);
    }
}

