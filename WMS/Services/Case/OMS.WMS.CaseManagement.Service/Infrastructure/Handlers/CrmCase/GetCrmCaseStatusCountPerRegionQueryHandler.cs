namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCrmCaseStatusCountPerRegionQueryHandler : IRequestHandler<GetCrmCaseStatusCountPerRegionQuery, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;

    public GetCrmCaseStatusCountPerRegionQueryHandler(ICRMCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(GetCrmCaseStatusCountPerRegionQuery query, CancellationToken cancellationToken)
    {
        var data = await _crmCaseService.GetV2CrmCaseStatusCountResponsePerRegionAsync();
        return OMSResponse.CustomExistsResponse(data);
    }
}

