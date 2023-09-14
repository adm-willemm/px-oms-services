using BuildingBlocks.Domain.Enums;
using OMS.WMS.Inventory.Service.Models.Output;

namespace OMS.WMS.Inventory.Api.Request
{
    public record ReportRequest
    {
        public string? FileName { get; set; }
        public ReportTypeEnum ReportType { get; set; }
        public List<ProductClassOutputModel> ReportData { get; set; }
    }
}
