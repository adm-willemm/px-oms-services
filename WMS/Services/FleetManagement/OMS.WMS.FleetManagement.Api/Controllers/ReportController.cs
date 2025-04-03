using Azure;
using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.FleetManagement.Data;
using OMS.WMS.FleetManagement.Data.Requests;
using OMS.WMS.FleetManagement.Service.Commands;
using OMS.WMS.FleetManagement.Service.Commands.Vehicles;
using OMS.WMS.FleetManagement.Service.Query.Report;
using OMS.WMS.FleetManagement.Service.Query.Vehicles;
using Swashbuckle.AspNetCore.Annotations;

namespace OMS.WMS.FleetManagement.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReportController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ReportController(IMediator mediator) => _mediator = mediator;

        [HttpPost, Route("GetFleetManagement")]
        public async Task<IActionResult> GetFleetManagement([FromBody] GetFleetManagementRequest request)
        {
            var response = await _mediator.Send(new GetFleetManagementQuery(request.Pagination, request.Filter));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
