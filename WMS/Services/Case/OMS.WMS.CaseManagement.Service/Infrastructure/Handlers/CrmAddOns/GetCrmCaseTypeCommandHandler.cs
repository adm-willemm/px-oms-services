namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseTypeCommandHandler : IRequestHandler<GetCrmCaseTypeQuery, OMSResponse>
{
    private readonly ICrmAddonsService _addOns;

    public GetCrmCaseTypeCommandHandler(ICrmAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetCrmCaseTypeQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllCaseTypesAsync()).Adapt<IEnumerable<CrmCaseTypeOutputModel>>());
    }
}

