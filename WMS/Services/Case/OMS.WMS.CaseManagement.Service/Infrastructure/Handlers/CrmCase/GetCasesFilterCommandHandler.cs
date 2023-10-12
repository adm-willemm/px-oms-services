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
        var mappedData = data.EntityData.Adapt(crmPaginatedData.CrmCaseData);

        CrmCaseOutputPaginatedData pagedData = new()
        {
            TotalCases = data.TotalCount,
            CrmCaseData = mappedData
        };

        var details = PagedList<CrmCaseOutputModel>.Create(mappedData!, query.CaseFilterRequest.PageNumber, query.CaseFilterRequest.PageSize, pagedData.TotalCases);

        if (details.IsNull())
        {
            return OMSResponse.CustomExistsResponse(details);
        }

        pagedData.TotalPages = details.TotalPages;
        pagedData.TotalCases = details.TotalCount;
        pagedData.CurrentPage = details.CurrentPage;
        pagedData.PageSize = details.PageSize;

        pagedData.CrmCaseData!.SortByProperty(c => c.Created, sortBy: query.CaseFilterRequest.SortBy);
        return OMSResponse.CustomExistsResponse(pagedData);
    }
}

