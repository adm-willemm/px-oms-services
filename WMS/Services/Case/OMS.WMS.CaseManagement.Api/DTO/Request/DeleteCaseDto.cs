namespace OMS.WMS.CaseManagement.Api.DTO.Request;

public record DeleteCaseDto  
{ 
    public Guid? CaseId { get; set; }
}
