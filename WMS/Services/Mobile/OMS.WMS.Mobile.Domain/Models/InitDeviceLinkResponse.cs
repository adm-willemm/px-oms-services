
using System.Net;

namespace OMS.WMS.Mobile.Domain.Models;

public class InitDeviceLinkResponse
{
    public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.BadRequest;
    public Guid DeviceId { get; set; } = Guid.Empty;
    public Exception? Exception { get; set; }
}
