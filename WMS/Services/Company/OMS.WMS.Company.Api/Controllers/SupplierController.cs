using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Data.Requests.Suppliers;
using OMS.WMS.Company.Data.Responses.Supplier;
using OMS.WMS.Company.Service.Command.Suppliers;
using OMS.WMS.Company.Service.Query.Suppliers;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SupplierController : ControllerBase
{
    private readonly IMediator _mediator;
    public SupplierController(IMediator mediator) => _mediator = mediator;

    [HttpGet, Route("GetSupplierById/{id}")]
    [ProducesResponseType(typeof(SupplierResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSupplierById(Guid id)
    {
        var response = await _mediator.Send(new GetSupplierByCompanyIdQuery(id));
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetAllSuppliers")]
    [ProducesResponseType(typeof(List<SupplierResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllSuppliers(int page = 1, int pageSize = 20)
    {
        var response = await _mediator.Send(new GetAllSuppliersQuery(page, pageSize));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateSupplier")]
    public async Task<IActionResult> CreateSupplier(CreateSupplierRequest createSupplierRequest)
    {
        var response = await _mediator.Send(new CreateSupplierCommand(createSupplierRequest));
        return StatusCode(response.ResponseCode, response);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateSupplier")]
    public async Task<IActionResult> UpdateSupplier(UpdateSupplierRequest updateSupplierRequest)
    {
        var response = await _mediator.Send(new UpdateSupplierCommand(updateSupplierRequest));
        return StatusCode(response.ResponseCode, response);
    }    
}