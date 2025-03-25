namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseStatusesCommandHandler : IRequestHandler<GetCrmCaseStatusesQuery, OMSResponse>
{
    private readonly ICrmAddonsService _addOns;

    public GetCrmCaseStatusesCommandHandler(ICrmAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetCrmCaseStatusesQuery command, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllCaseStatusesAsync()).Adapt<IEnumerable<CrmCasePriorityOutputModel>>());
    }
}


