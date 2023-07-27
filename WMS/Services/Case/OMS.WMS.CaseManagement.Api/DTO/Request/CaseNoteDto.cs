namespace OMS.WMS.CaseManagement.Api.DTO.Request;

public record AddCaseNoteDto 
{
    public Guid CaseId { get; set; }
    public string? Note { get; set; }  
}