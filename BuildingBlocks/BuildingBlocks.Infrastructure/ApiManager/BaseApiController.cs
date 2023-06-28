using Microsoft.AspNetCore.Mvc;

namespace BuildingBlocks.Infrastructure.ApiManager
{
    [ApiController]
    public class BaseApiController<T> : ControllerBase
        where T : class
    {
    }
}