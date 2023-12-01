
using System.Net;

using Microsoft.AspNetCore.Mvc;
using MediatR;

namespace OMS.WMS.Mobile.Controllers;

//using Utilities.Service.Extensions;

[Route("api/[controller]")]
[ApiController]
public class RegistrationController : ControllerBase
{
    #region ctor & declarations

    private readonly IMediator _mediator;
    private readonly IConfiguration _configuration;

    public RegistrationController(
                    IMediator mediator,
                    IConfiguration configuration)
    {
        _mediator = mediator;
        _configuration = configuration;
    }

    #endregion

    [HttpPost("InitiateDeviceLink/{pid}")]
    public async Task<IActionResult> InitiateDeviceLink(string pid)
    {
        var result = await _mediator.Send(new Domain.Models.InitDeviceLinkCommand(Guid.Parse(pid)));

        return await Task.FromResult(StatusCode((int)HttpStatusCode.OK, result));
    }
    [HttpPost("CompleteDeviceLink")]
    public async Task<IActionResult> CompleteDeviceLink([FromBody] BuildingBlocks.Domain.Models.DeviceDto device)
    {
        /// todo:   validate fully populated device-dto, update to database & update device status to active!
        return await Task.FromResult(StatusCode((int)HttpStatusCode.BadRequest, new NotSupportedException()));
    }

    //[HttpPost("UploadDocument")]
    //public async Task<IActionResult> UploadDocument([FromForm] Utilities.Service.Models.DocumentStorageRequest request)
    //{
    //    request.StorageContext = "companies";
    //    //  todo:   validate - reference-id is not empty & also storage-context to be one of the two supported types(dir-paths)!
    //    //  build root path for ../docs-root-path/companies/{company-id}/
    //    request.RootPath = request.ReferenceId.EnsureDirPathExists(_configuration.GetValue<string>("docs-root-path"), request.StorageContext.Trim().ToLower());
    //    var response = await _mediator.Send(new Utilities.Service.Infrastructure.Commands.UploadDocumentCommand(request) { });

    //    return StatusCode(ApiStatusConstants.OK, response);
    //}

    //[Produces("application/json")]
    //[HttpPost, Route("CreateAddress")]
    //public async Task<IActionResult> CreateAddress(BuildingBlocks.Domain.Models.AddressDto model)
    //{
    //    var response = await _mediator.Send(new CreateAddressCommand(model));
    //    return StatusCode(response.ResponseCode, response);
    //}

    //// GET: api/<Registration>
    //[HttpGet]
    //public IEnumerable<string> Get()
    //{
    //    return new string[] { "value1", "value2" };
    //}

    //// GET api/<Registration>/5
    //[HttpGet("{id}")]
    //public string Get(int id)
    //{
    //    return "value";
    //}

    //// POST api/<Registration>
    //[HttpPost]
    //public void Post([FromBody] string value)
    //{
    //}

    //// PUT api/<Registration>/5
    //[HttpPut("{id}")]
    //public void Put(int id, [FromBody] string value)
    //{
    //}

    //// DELETE api/<Registration>/5
    //[HttpDelete("{id}")]
    //public void Delete(int id)
    //{
    //}
}
