using BuildingBlocks.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Retailer.Data.Requests.Address;
using OMS.WMS.Retailer.Data.Requests.Contact;
using OMS.WMS.Retailer.Service.Command.Address;
using OMS.WMS.Retailer.Service.Command.Contacts;

namespace OMS.WMS.Retailer.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ContactsController : ControllerBase
{
    private readonly IMediator _mediator;
    public ContactsController(IMediator mediator)
    {
        _mediator = mediator;
    }


    [Produces("application/json")]
    [HttpPost, Route("CreateAddress")]
    public async Task<IActionResult> CreateAddress(CreateAddressRequest createAddressRequest)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new CreateAddressCommand(createAddressRequest));

        return Ok(response);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreatePerson/{companyId}")]
    public async Task<IActionResult> CreatePerson(CreatePersonRequest createPersonRequest, Guid companyId)
    {
        if (!ModelState.IsValid)
            return await ResponseHandler.BadRequest(ModelState);

        var response = await _mediator.Send(new CreatePersonCommand(createPersonRequest, companyId));
        return Ok(response);
    }
}