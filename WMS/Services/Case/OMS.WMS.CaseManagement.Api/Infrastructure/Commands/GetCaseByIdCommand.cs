namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands;

public class GetCaseByIdCommand : IRequest<CRMCase> 
{
    public string CaseId { get; } 
     
    public GetCaseByIdCommand(string caseId)  
    {
        CaseId = caseId; 
    }
}
