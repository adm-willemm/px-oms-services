using BuildingBlocks.Domain.Models;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Retailer.Data.Requests.RetailerNotes;
using OMS.WMS.Retailer.Service.Command.RetailerNotes;
using OMS.WMS.Retailer.Service.Query.RetailerNotes;

namespace OMS.WMS.Retailer.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RetailerNoteController : ControllerBase
{
    private readonly IMediator _mediator;
    public RetailerNoteController(IMediator mediator) => _mediator = mediator;

    [HttpGet, Route("GetRetailerNotes/{retailerId}")]
    [ProducesResponseType(typeof(List<RetailerNoteDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRetailerNotes(Guid retailerId)
    {
        var response = await _mediator.Send(new GetRetailerNotesQuery(retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPost, Route("CreateRetailerNote/{retailerId}")]
    public async Task<IActionResult> CreateRetailerNotes(CreateRetailerNoteRequest createRetailerNoteRequest, Guid retailerId)
    {
        var response = await _mediator.Send(new CreateRetailerNoteCommand(createRetailerNoteRequest, retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpPatch, Route("UpdateRetailerNote/{retailerId}")]
    public async Task<IActionResult> UpdateRetailerNotes(UpdateRetailerNoteRequest updateRetailerNoteRequest, Guid retailerId)
    {
        var response = await _mediator.Send(new UpdateRetailerNoteCommand(updateRetailerNoteRequest, retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }

    [Produces("application/json")]
    [HttpDelete, Route("DeleteRetailerNote/{retailerId}/{retailerNoteId}")]
    public async Task<IActionResult> DeleteRetailerNote(Guid retailerId, Guid retailerNoteId)
    {
        var response = await _mediator.Send(new DeleteRetailerNotesCommand(retailerNoteId, retailerId));
        return StatusCode(response.ResponseCode, response.ResponseData);
    }
}