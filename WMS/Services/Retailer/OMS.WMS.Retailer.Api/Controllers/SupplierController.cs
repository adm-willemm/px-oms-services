using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Retailer.Data.Requests.Suppliers;
using OMS.WMS.Retailer.Service.Command.Suppliers;

namespace OMS.WMS.Retailer.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SupplierController : ControllerBase
{
    private readonly IMediator _mediator;
    public SupplierController(IMediator mediator) => _mediator = mediator;

    [Produces("application/json")]
    [HttpPost, Route("CreateSupplier")]
    public async Task<IActionResult> CreateSupplier(CreateSupplierRequest createSupplierRequest, Guid companyId)
    {
        var response = await _mediator.Send(new CreateSupplierCommand(createSupplierRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateSupplier")]
    public async Task<IActionResult> UpdateSupplier(UpdateSupplierRequest updateSupplierRequest, Guid companyId)
    {
        var response = await _mediator.Send(new UpdateSupplierCommand(updateSupplierRequest, companyId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}
