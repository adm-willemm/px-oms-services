using BuildingBlocks.Domain.Enums;

namespace BuildingBlocks.Domain.Models.Request
{
    public record ReportRequest
    {
        public string? FileName { get; set; }
        public ReportTypeEnum ReportType { get; set; }
        public List<object>? ReportData { get; set; }
    }
}
