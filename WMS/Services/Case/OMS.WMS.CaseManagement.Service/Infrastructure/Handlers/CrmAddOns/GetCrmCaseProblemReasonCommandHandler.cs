namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseProblemReasonCommandHandler : IRequestHandler<GetCrmCaseProblemReasonQuery, OMSResponse>
{
    private readonly ICrmAddonsService _addOns;

    public GetCrmCaseProblemReasonCommandHandler(ICrmAddonsService addOns)
    {
        _addOns = addOns;
    } 
    public async Task<OMSResponse> Handle(GetCrmCaseProblemReasonQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllCaseProblemReasonsAsync()).Adapt<IEnumerable<CrmCaseProblemReasonOutputModel>>());
    }
}


