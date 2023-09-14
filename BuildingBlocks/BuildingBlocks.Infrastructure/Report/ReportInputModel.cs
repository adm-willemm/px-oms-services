using BuildingBlocks.Domain.Enums;

namespace BuildingBlocks.Infrastructure.Report
{
    public record ReportInputModel
    {
        public string? FileName { get; set; }
        public ReportTypeEnum ReportType { get; set; }
        public List<object>? ReportData { get; set; }
    }
}
