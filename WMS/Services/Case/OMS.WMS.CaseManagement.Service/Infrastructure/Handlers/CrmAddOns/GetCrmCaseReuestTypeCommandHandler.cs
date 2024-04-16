namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseReuestTypeCommandHandler : IRequestHandler<GetCrmCaseRequestTypeQuery, OMSResponse>
{
    private readonly ICrmAddonsService _addOns;

    public GetCrmCaseReuestTypeCommandHandler(ICrmAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetCrmCaseRequestTypeQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllCaseRequestTypesAsync()).Adapt<IEnumerable<CrmCaseRequestTypeOutputModel>>());
    }
}

