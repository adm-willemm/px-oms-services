namespace OMS.WMS.CaseManagement.Api.Request;

public record DeleteCaseRequest
{
    public Guid? CaseId { get; set; }
}
