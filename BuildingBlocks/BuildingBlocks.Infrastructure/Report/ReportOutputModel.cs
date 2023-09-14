using BuildingBlocks.Domain.Enums;

namespace BuildingBlocks.Infrastructure.Report
{
    public record ReportOutputModel
    (
        string? FileName,
        ReportTypeEnum ReportType,
        byte[]? Content,
        string? ContentType
    );
}
