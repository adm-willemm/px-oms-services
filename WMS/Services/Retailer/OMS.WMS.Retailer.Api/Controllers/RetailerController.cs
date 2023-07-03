using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace OMS.WMS.Retailer.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RetailerController : ControllerBase
    {
        private readonly IMediator _mediator;
        public RetailerController(IMediator mediator)
        {
            _mediator = mediator;
        }
    }
}