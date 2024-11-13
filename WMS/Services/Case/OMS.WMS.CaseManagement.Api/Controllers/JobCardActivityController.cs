using BuildingBlocks.Domain.Models;
using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;
using OMS.WMS.Company.Service.Query.Company;

namespace OMS.WMS.CaseManagement.Api.Controllers
{
    //[Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class JobCardActivityController : ControllerBase
    {
        private readonly IMediator _mediator;

        public JobCardActivityController(IMediator mediator)
        {
            _mediator = mediator;
        }
    }
}
