using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.Utilities.Api.Infrastructure.Commands;
using OMS.WMS.Utilities.Api.Infrastructure.Queries;

namespace OMS.WMS.Utilities.Api.Infrastructure.Handlers;

public class CreateDocumentCommandHandler : IRequestHandler<CreateDocumentCommand, SpResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public CreateDocumentCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<SpResponse> Handle(CreateDocumentCommand command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateAsyncWithResult(UtilitiesQueries.CreateDocument, command.CreateDocumentInputModel
            );
        return operation;
    }
}

