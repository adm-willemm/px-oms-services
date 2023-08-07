namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;

public record GetCaseByIdQuery : IRequest<OMSResponse>
{
    public string CaseId { get; }

    public GetCaseByIdQuery(string caseId)
    {
        CaseId = caseId;
    }
}
