using OMS.WMS.CaseManagement.Api.Responses;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class GetCaseByIdCommand : IRequest<CrmCaseOutputModel> 
{
    public string CaseId { get; } 
     
    public GetCaseByIdCommand(string caseId)  
    {
        CaseId = caseId; 
    }
}
