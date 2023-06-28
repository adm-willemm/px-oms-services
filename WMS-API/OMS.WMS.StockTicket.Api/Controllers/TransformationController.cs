using BuildingBlocks.Domain;
using BuildingBlocks.Domain.Models.Request.StockTicketRequests;
using BuildingBlocks.Infrastructure;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace OMS.WMS.StockTicket.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TransformationController : ControllerBase
{
    /// <summary>
    /// generate a pick-slip for the specified ticket-id
    /// </summary>
    /// <param name="model">id of the ticket to issue the pick-slip against</param>
    [HttpPost("GeneratePS/{forTicket}")]
    public async Task<IActionResult> GeneratePickSlip([FromQuery] Guid forTicket)
    {
        //  use inbound ticket-id to generate a corresponding pick-slip
        return await ResponseHandler.Success<StockTicketDto>(
                            new StockTicketDto
                            {
                                Id = Guid.NewGuid()
                            });
    }
    /// <summary>
    /// generate a goods received note for the specified ticket-id
    /// </summary>
    /// <param name="model">id of the ticket to issue the grn against</param>
    [HttpPost("GenerateGRN/{forTicket}")]
    public async Task<IActionResult> GenerateGRN([FromQuery] Guid forTicket)
    {
        //  use inbound ticket-id to generate a corresponding grn
        return await ResponseHandler.Success<StockTicketDto>(
                            new StockTicketDto
                            {
                                Id = Guid.NewGuid(),
                                
                            });
    }
    /// <summary>
    /// generate a goods issued note for the specified ticket-id
    /// </summary>
    /// <param name="model">id of the ticket to issue the gin against</param>
    [HttpPost("GenerateGIN/{forTicket}")]
    public async Task<IActionResult> GenerateGIN([FromQuery] Guid forTicket)
    {
        //  use inbound ticket-id to generate a corresponding gin
        return await ResponseHandler.Success<StockTicketDto>(
                            new StockTicketDto
                            {
                                Id = Guid.NewGuid(),

                            });
    }
}
