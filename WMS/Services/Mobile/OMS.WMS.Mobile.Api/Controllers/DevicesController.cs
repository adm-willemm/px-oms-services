
using Microsoft.AspNetCore.Mvc;

using MediatR;
using Azure.Core;
using Amazon.Runtime.Internal;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.Mobile.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DevicesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DevicesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Get([FromBody] Domain.Models.GetDevicesRequest request)
        {
            var response = await _mediator.Send(new Domain.Models.GetDevicesQuery(request.Pagination, request.Filter));

            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(Guid id)
        {            
            var response = await _mediator.Send(new Domain.Models.GetDeviceByIdQuery(id));
            return StatusCode(response.ResponseCode, response);            
        }

        [HttpGet, Route("GetWarehouseByPersonId/{personId}")]
        public async Task<IActionResult> GetWarehouseByPersonId(Guid personId)
        {
            var response = await _mediator.Send(new Domain.Models.GetWarehouseByPersonIdQuery(personId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetAllDeviceStatuses")]
        public async Task<IActionResult> GetAllDeviceStatuses()
        {
            var response = await _mediator.Send(new Domain.Models.GetAllDeviceStatusesQuery());
            return StatusCode(response.ResponseCode, response);
        }
    }
}
