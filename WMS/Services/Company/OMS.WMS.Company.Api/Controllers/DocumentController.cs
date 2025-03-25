using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Company.Service.Query.General;

namespace OMS.WMS.Company.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DocumentController : ControllerBase
{
    private readonly IMediator _mediator;
    public DocumentController(IMediator mediator) => _mediator = mediator;

    [HttpGet, Route("GetDocumentCategories")]
    public async Task<IActionResult> GetDocumentCategories()
    {
        var response = await _mediator.Send(new GetDocumentCategoriesQuery());
        return StatusCode(response.ResponseCode, response);
    }

    [HttpGet, Route("GetDocumentTypes")]
    public async Task<IActionResult> GetDocumentTypes()
    {
        var response = await _mediator.Send(new GetDocumentTypesQuery());
        return StatusCode(response.ResponseCode, response);
    }
}