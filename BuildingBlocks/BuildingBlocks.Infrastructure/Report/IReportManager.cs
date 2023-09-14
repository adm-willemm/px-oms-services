using BuildingBlocks.Domain.Models.Response;

namespace BuildingBlocks.Infrastructure.Report
{
    public interface IReportManager
    {
        Task<ReportOutputModel> GenerateCsvReportAsync(ReportInputModel model);
    }
}
