namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;

public record GetCaseOverviewByIdQuery : IRequest<OMSResponse>
{
    public Guid CaseId { get; }

    public GetCaseOverviewByIdQuery(Guid caseId)
    {
        CaseId = caseId;
    }
}
 