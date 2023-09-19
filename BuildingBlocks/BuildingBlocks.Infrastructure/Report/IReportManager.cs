using BuildingBlocks.Domain.Models.Request;
using BuildingBlocks.Domain.Models.Response;

namespace BuildingBlocks.Infrastructure.Report
{
    public interface IReportManager
    {
        Task<ReportResponse> GenerateCsvReportAsync(ReportRequest model);
    }
}
