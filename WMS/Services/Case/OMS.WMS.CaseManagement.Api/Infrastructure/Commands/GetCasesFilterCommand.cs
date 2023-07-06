using BuildingBlocks.Domain.Models.Response;
using OMS.WMS.CaseManagement.Api.Requests.FilterRequests;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class GetCasesFilterCommand : IRequest<PagedList<CRMCase>> 
{
    public CaseFilterRequest CaseFilterRequest { get; }
     
    public GetCasesFilterCommand(CaseFilterRequest model)  
    {
        CaseFilterRequest = model; 
    }
}
