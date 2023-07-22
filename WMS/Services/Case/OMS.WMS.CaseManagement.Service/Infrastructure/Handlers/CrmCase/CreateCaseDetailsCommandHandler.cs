using BuildingBlocks.Infrastructure.RepositoryManager.Dapper.Contracts;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class CreateCaseDetailsCommandHandler : IRequestHandler<CreateCaseDetailsCommand, OMSResponse>
{
    private readonly ICreateUpdateQuery _createUpdateQuery;

    public CreateCaseDetailsCommandHandler(ICreateUpdateQuery createUpdateQuery)
    {
        _createUpdateQuery = createUpdateQuery;
    }

    public async Task<OMSResponse> Handle(CreateCaseDetailsCommand command, CancellationToken cancellationToken)
    {
        var operation = await _createUpdateQuery.CreateOrUpdateAsyncWithResult(CaseQueryConstants.CreateCRMCaseDetails,
            command.CreateCaseDetailsInputModel);

        return OMSResponse.CreateResponse(operation);
    }
}

