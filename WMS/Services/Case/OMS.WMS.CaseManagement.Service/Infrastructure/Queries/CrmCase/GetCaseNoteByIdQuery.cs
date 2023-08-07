namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;

public record GetCaseNoteByIdQuery : IRequest<OMSResponse> 
{ 
    public Guid NoteId { get; }  
    public GetCaseNoteByIdQuery(Guid noteId) 
    {
        NoteId = noteId;    
    }
}
