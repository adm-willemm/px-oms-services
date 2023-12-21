using Azure.Core;
using Azure;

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
        
        return OMSResponse.CustomExistsResponse(
                    new
                    {
                        Data = mappedData,
                        CurrentPage = query.pagination.Page,
                        PageSize = query.pagination.PageSize,
                        OrderBy = query.pagination.SortBy,
                        TotalPages = (int)Math.Ceiling(data.TotalCount / (double)query.pagination.PageSize)
                    });        
    }
}

