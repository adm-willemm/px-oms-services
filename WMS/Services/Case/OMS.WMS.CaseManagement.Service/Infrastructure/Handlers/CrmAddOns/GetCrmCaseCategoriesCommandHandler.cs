namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmAddOns;

public class GetCrmCaseCategoriesCommandHandler : IRequestHandler<GetCrmCaseCategoryQuery, OMSResponse>
{
    private readonly ICrmAddonsService _addOns; 

    public GetCrmCaseCategoriesCommandHandler(ICrmAddonsService addOns)
    {
        _addOns = addOns; 
    }

    public async Task<OMSResponse> Handle(GetCrmCaseCategoryQuery query, CancellationToken cancellationToken)
    {
        return OMSResponse.CustomExistsResponse((await _addOns.GetAllCaseCategoriesAsync()).Adapt<IEnumerable<CrmCaseCategoryOutputModel>>());
    }
}


