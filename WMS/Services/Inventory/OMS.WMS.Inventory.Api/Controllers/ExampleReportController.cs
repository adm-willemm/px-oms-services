using BuildingBlocks.Infrastructure.Report;
using OMS.WMS.Inventory.Api.Request;

namespace OMS.WMS.Inventory.Api.Controllers
{
    [Route("api/document/[controller]")]
    [ApiController]
    public class ExampleReportController : ControllerBase
    {
        private readonly IReportManager _reportSvc;

        public ExampleReportController(IReportManager reportSvc)
        {
            _reportSvc = reportSvc;
        }

        [HttpPost("DownloadReportAsCsv")]
        public async Task<IActionResult> DownloadReportAsCsv(Request.ReportRequest request)
        {
            var model = request.Adapt<BuildingBlocks.Domain.Models.Request.ReportRequest>();
            var response = await _reportSvc.GenerateCsvReportAsync(model);
            return File(response.Content, response.ContentType, response.FileName);
        }
    }
}
