namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetJobCardTypesCommandHandler : IRequestHandler<GetJobCardTypesQuery, OMSResponse>
{
    private readonly ICrmAddonsService _addOns;
     
    public GetJobCardTypesCommandHandler(ICrmAddonsService addOns)
    {
        _addOns = addOns;
    }

    public async Task<OMSResponse> Handle(GetJobCardTypesQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllCaseCategoriesAsync()).Adapt<IEnumerable<JobCardTypeOutputModel>>());
    }
}


