using Azure.Core;
using Azure;

namespace OMS.WMS.CaseManagement.Service.Infrastructure.Handlers.CrmCase;

public class GetAllCRMCaseDocumentsHandler : IRequestHandler<GetAllCRMCaseDocumentsQuery, OMSResponse>
{
    private readonly ICRMCaseService _crmCaseService;

    public GetAllCRMCaseDocumentsHandler(ICRMCaseService crmCaseService)
    {
        _crmCaseService = crmCaseService;
    }

    public async Task<OMSResponse> Handle(GetAllCRMCaseDocumentsQuery query, CancellationToken token)
    {
        var crmPaginatedData = new CrmCaseOutputPaginatedData();
        var data = await _crmCaseService.GetAllCrmCaseDocuments(query.pagination, query.Filter, token);            
        
        return OMSResponse.CustomExistsResponse(data);        
    }
}

