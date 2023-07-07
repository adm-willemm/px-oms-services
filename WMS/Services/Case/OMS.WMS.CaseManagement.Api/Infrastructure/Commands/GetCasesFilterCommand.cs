using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.CaseManagement.Api.Requests.FilterRequests;
using OMS.WMS.CaseManagement.Api.Responses;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class GetCasesFilterCommand : IRequest<List<CrmCaseOutputModel>> 
{
    public CaseFilterRequest CaseFilterRequest { get; }
     
    public GetCasesFilterCommand(CaseFilterRequest model)  
    {
        CaseFilterRequest = model; 
    }
}
