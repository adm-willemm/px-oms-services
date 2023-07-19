using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class CreateCaseDetailsCommandHandler : IRequestHandler<CreateCaseDetailsCommand, OMSResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public CreateCaseDetailsCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<OMSResponse> Handle(CreateCaseDetailsCommand command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateOrUpdateAsyncWithResult(CaseQueries.CreateCRMCaseDetails,
            command.CreateCaseDetailsInputModel);

        return OMSResponse.CreateResponse(operation);
    }
}

