namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCasesFilterCommandHandler : IRequestHandler<GetCasesFilterQuery, OMSResponse>
{
    private readonly ICrmCaseService _crmCaseService;

    public GetCasesFilterCommandHandler(ICrmCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(GetCasesFilterQuery query, CancellationToken cancellationToken)
    {
        var crmPaginatedData = new CrmCaseOutputPaginatedData();
        var data = await _crmCaseService.GetCasesByFilterAsync(query.CaseFilterRequest);
        var mappedData = data.Adapt(crmPaginatedData.CrmCaseData);
        return OMSResponse.CustomExistsResponse(mappedData);
    }
}

