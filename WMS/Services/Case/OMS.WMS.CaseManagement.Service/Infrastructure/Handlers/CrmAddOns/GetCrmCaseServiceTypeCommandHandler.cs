namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseServiceTypeCommandHandler : IRequestHandler<GetCrmCaseServiceTypeQuery, OMSResponse>
{
    private readonly ICrmAddonsService _addOns;

    public GetCrmCaseServiceTypeCommandHandler(ICrmAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetCrmCaseServiceTypeQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllCaseServiceTypesAsync()).Adapt<IEnumerable<CrmCaseServiceTypeOutputModel>>());
    }
}

