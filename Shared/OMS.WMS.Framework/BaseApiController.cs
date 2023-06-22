using Microsoft.AspNetCore.Mvc;

namespace OMS.WMS.Framework
{
    [ApiController]
    public class BaseApiController<T> : ControllerBase
        where T : class
    {
    }
}