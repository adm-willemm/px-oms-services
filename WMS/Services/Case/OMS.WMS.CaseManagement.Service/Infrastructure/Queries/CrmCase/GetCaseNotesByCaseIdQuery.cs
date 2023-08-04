namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;

public record GetCaseNotesByCaseIdQuery : IRequest<OMSResponse>
{ 
    public Guid CaseId { get; }  

    public GetCaseNotesByCaseIdQuery(Guid caseId) 
    {
        CaseId = caseId;  
    }
}
