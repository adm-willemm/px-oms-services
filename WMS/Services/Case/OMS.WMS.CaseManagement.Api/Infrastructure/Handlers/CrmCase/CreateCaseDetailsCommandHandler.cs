using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class CreateCaseDetailsCommandHandler : IRequestHandler<CreateCaseDetailsCommand, CaseDetailsCreationOutputModel> 
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public CreateCaseDetailsCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<CaseDetailsCreationOutputModel> Handle(CreateCaseDetailsCommand  command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateAsyncWithResult(CaseQueries.CreateCRMCaseDetails, 
            command.CreateCaseInputModel );

        var model = new CaseDetailsCreationOutputModel
        {
            CaseId = operation.Data?.ToString(),
            Response = operation.Adapt<SpResponse>(),
        };

        return model;
    }
}

