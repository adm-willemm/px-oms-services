namespace OMS.WMS.CaseManagement.Api.Request;

public record CancelCaseRequest
{
    public Guid CaseId { get; set; }
    public int ResolutionTypeId { get; set; }
    public string? ResolutionTypeOther { get; set; }
    public string? Comment { get; set; }
}


