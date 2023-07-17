using BuildingBlocks.Domain.Constants;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace BuildingBlocks.Infrastructure
{
    public static class ResponseHandler
    {
        public static async Task<IActionResult> Success<T>(T data)
        {
            return await Task.FromResult(new OkObjectResult(data));
        }
        public static async Task<IActionResult> Accepted<T>(string location, T data)
        {
            return await Task.FromResult(new AcceptedResult(location, data));
        }
        public static async Task<IActionResult> Created<T>(T data)
        {
            return await Task.FromResult(
                                new CreatedAtActionResult(
                                            nameof(Success),
                                            "data", data, data));
        }
        public async static Task<IActionResult> NoContent()
        {
            return await Task.FromResult(new NoContentResult());
        }

        public async static Task<IActionResult> NotFound<T>(T data)
        {
            return await Task.FromResult(new NotFoundObjectResult(data));
        }


        public async static Task<IActionResult> NotFound()
        {
            return await Task.FromResult(new NotFoundResult());
        }
        public async static Task<IActionResult> BadRequest()
        {
            return await Task.FromResult(new BadRequestResult());
        }

        public async static Task<IActionResult> Forbid()
        {
            return await Task.FromResult(new ForbidResult());
        }

        public async static Task<IActionResult> BadRequest<T>(T data)
        {
            return await Task.FromResult(new BadRequestObjectResult(data));
        }
        public async static Task<IActionResult> BadRequest(Exception ex)
        {
            return await Task.FromResult(new BadRequestObjectResult(ex));
        }
        public async static Task<IActionResult> Unauthorized()
        {
            return await Task.FromResult(new UnauthorizedResult());
        }
        public async static Task<IActionResult> UnprocessableEntity(Exception ex)
        {
            return await Task.FromResult(new UnprocessableEntityObjectResult(ex));
        }

        public async static Task<IActionResult> Error(Exception ex, HttpStatusCode code = HttpStatusCode.BadRequest)
        {
            return await Task.FromResult(
                                new BadRequestObjectResult(
                                        new
                                        {
                                            Success = false,
                                            Error = new
                                            {
                                                Exception = ex,
                                                StatusCode = code
                                            }
                                        }));
        }

        public static async Task<IActionResult> StatusResponse<T>(int code, T data)
        {
            switch (code)
            {
                case ApiStatusConstants.OK:
                    return await Success(data);
                case ApiStatusConstants.NotFound:
                    return await NotFound();
                case ApiStatusConstants.BadRequest:
                    return await BadRequest(data);
                case ApiStatusConstants.Unauthorized:
                    return await Unauthorized();
                case ApiStatusConstants.Forbidden:
                    return await Forbid();
                default:
                    return new UnprocessableEntityObjectResult(data);
            }
        }
    }
}
