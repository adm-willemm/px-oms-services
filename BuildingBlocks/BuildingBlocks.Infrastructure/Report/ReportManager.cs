using BuildingBlocks.Domain.Constants;
using BuildingBlocks.Domain.Models.Request;
using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace BuildingBlocks.Infrastructure.Report
{
    public class ReportManager : IReportManager
    {
        public async Task<ReportResponse> GenerateCsvReportAsync(ReportRequest model)
        {
            model.FileName ??= "report";
            var report = await FileHelper.GenerateCsv(model.ReportData);

            ReportResponse reportOutput = new(
                $"{model.FileName}{ContentTypeConstants._contentTypeToExtensionMap[ContentTypeConstants.Csv]}",
                Domain.Enums.ReportTypeEnum.Csv,
                 report,
                ContentTypeConstants.Csv
            );

            FileContentResult contentResult = new(report,
                ContentTypeConstants.Csv)
            {
                FileDownloadName = model.FileName
            };
            return reportOutput;
        }
    }

}
