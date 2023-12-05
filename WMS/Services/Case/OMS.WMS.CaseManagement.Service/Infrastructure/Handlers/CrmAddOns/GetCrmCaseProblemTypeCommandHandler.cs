namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseProblemTypeCommandHandler : IRequestHandler<GetCrmCaseProblemTypeQuery, OMSResponse>
{
    private readonly ICrmAddonsService _addOns;

    public GetCrmCaseProblemTypeCommandHandler(ICrmAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetCrmCaseProblemTypeQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllCaseProblemTypesAsync()).Adapt<IEnumerable<CrmCaseProblemTypeOutputModel>>());
    }
}


