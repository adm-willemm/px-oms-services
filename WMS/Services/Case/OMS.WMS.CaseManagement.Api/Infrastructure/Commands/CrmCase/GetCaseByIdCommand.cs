namespace OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

public class GetCaseByIdCommand : IRequest<CrmCaseOutputModel>
{
    public string CaseId { get; }

    public GetCaseByIdCommand(string caseId)
    {
        CaseId = caseId;
    }
}
