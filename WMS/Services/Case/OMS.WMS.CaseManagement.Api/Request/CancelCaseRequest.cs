namespace OMS.WMS.CaseManagement.Api.Request;

public record CancelCaseRequest
{
    public Guid CaseId { get; set; }
    public int ResolutionTypeId { get; set; }
    public string? ResolutionTypeOther { get; set; }
    public string? Comment { get; set; }

    public Guid CreatedBy { get; set; }

    public DateTimeOffset Created { get; set; }

    public Guid ModifiedBy { get; set; }

    public DateTimeOffset Modified { get; set; }
}


