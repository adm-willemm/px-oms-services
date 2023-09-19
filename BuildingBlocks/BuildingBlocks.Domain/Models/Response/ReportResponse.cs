using BuildingBlocks.Domain.Enums;

namespace BuildingBlocks.Domain.Models.Response
{
    public record ReportResponse
    (
        string? FileName,
        ReportTypeEnum ReportType,
        byte[]? Content,
        string? ContentType
    );
}
