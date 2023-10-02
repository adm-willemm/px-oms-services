namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;

public record GetCaseByIdQuery : IRequest<OMSResponse>
{
    public Guid CaseId { get; }

    public GetCaseByIdQuery(Guid caseId)
    {
        CaseId = caseId;
    }
}
