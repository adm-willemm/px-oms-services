namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetCasesFilterCommandHandler : IRequestHandler<GetAllCRMCasesQuery, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;

    public GetCasesFilterCommandHandler(ICRMCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(GetAllCRMCasesQuery query, CancellationToken token)
    {
        var crmPaginatedData = new CrmCaseOutputPaginatedData();
        var data = await _crmCaseService.GetCasesByFilterAsync(query.pagination, query.Filter, token);
        var mappedData = data.EntityData.Adapt(crmPaginatedData.CrmCaseData);

        CrmCaseOutputPaginatedData pagedData = new()
        {
            TotalCases = data.TotalCount,
            CrmCaseData = mappedData
        };

        var details = PagedList<CrmCaseOutputModel>.Create(mappedData!, query.pagination.Page, query.pagination.PageSize, pagedData.TotalCases);

        if (details.IsNull())
        {
            return OMSResponse.CustomExistsResponse(details);
        }

        pagedData.TotalPages = details.TotalPages;
        pagedData.TotalCases = details.TotalCount;
        pagedData.CurrentPage = details.CurrentPage;
        pagedData.PageSize = details.PageSize;

        return OMSResponse.CustomExistsResponse(pagedData);
    }
}

