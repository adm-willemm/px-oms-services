namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetInternalCrmCaseStatusCountResponsePerOpenAssignedOverdueCategoryQueryHandler : IRequestHandler<GetInternalCrmCaseStatusCountResponsePerOpenAssignedOverdueCategoryQuery, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;

    public GetInternalCrmCaseStatusCountResponsePerOpenAssignedOverdueCategoryQueryHandler(ICRMCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(GetInternalCrmCaseStatusCountResponsePerOpenAssignedOverdueCategoryQuery query, CancellationToken cancellationToken)
    {
        var data = await _crmCaseService.GetInternalV2CrmCaseStatusCountResponsePerOpenAssignedOverdueCategoryAsync();
        return OMSResponse.CustomExistsResponse(data);
    }
}

