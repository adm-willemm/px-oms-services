namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCasePriorityCommandHandler : IRequestHandler<GetCrmCasePriorityQuery, OMSResponse>
{
    private readonly ICrmAddonsService _addOns;

    public GetCrmCasePriorityCommandHandler(ICrmAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetCrmCasePriorityQuery command, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllCasePrioritiesAsync()).Adapt<IEnumerable<CrmCasePriorityOutputModel>>());
    }
}


