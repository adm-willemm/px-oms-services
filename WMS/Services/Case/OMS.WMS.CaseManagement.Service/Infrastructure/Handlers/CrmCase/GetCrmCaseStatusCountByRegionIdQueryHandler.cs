namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCrmCaseStatusCountByRegionIdQueryHandler : IRequestHandler<GetCrmCaseStatusCountByRegionIdQuery, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;

    public GetCrmCaseStatusCountByRegionIdQueryHandler(ICRMCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(GetCrmCaseStatusCountByRegionIdQuery query, CancellationToken cancellationToken)
    {
        var data = await _crmCaseService.GetCrmCaseStatusCountResponseByRegionIdAsync(query.RegionId);
        return OMSResponse.CustomExistsResponse(data);
    }
}

