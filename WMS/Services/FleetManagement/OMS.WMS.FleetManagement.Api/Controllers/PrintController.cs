using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models.Configuration;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using OMS.WMS.FleetManagement.Data.Filters;
using OMS.WMS.FleetManagement.Data.Requests;
using OMS.WMS.FleetManagement.Service.Models.Output;
using OMS.WMS.FleetManagement.Service.Query.Report;
using Rotativa.AspNetCore;
using SharpCompress.Common;

namespace OMS.WMS.FleetManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class PrintController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly AppSettings _appSettingsConfig;
        public PrintController(IMediator mediator, IOptions<AppSettings> appSettingsConfig)
        {
            _mediator = mediator;
            _appSettingsConfig = appSettingsConfig.Value;
        }

        [HttpPost, Route("GetFleetManagement")]
        public async Task<IActionResult> GetFleetManagement([FromBody] GetFleetManagementFilter filter)
        {
            var response = await _mediator.Send(new GetPrintFleetManagementQuery(filter));
            var fleet = (List<vwFleetManagement>)response.ResponseData;

            var fleetOverview = new FleetManagementOverview()
            {
                Fleet = fleet,
                DateFrom = (filter.DateFrom != null)? filter.DateFrom.Value : null,
                DateTo = (filter.DateTo != null) ? filter.DateTo.Value : null,
                CountryCurrencyCode = filter.CountryCurrencyCode,
                CountryCode = filter.CountryCode,
            };

            return new ViewAsPdf("FleetManagement", fleetOverview)
            {
                PageOrientation = Rotativa.AspNetCore.Options.Orientation.Landscape,
                FileName = "FleetManagement.pdf"
            };
        }
    }
}
