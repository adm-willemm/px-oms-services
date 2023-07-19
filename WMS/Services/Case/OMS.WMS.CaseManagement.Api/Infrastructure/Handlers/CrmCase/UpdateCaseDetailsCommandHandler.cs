using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Handlers;

public class UpdateCaseDetailsCommandHandler : IRequestHandler<UpdateCaseDetailsCommand, OMSResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public UpdateCaseDetailsCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<OMSResponse> Handle(UpdateCaseDetailsCommand command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateOrUpdateAsyncWithResult(CaseQueries.UpdateCRMCaseDetails,
            command.UpdateCaseDetailsInputModel);

        return OMSResponse.UpdateResponse(operation);
    }
}

