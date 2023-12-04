
using System.Net;
using System.Text.Json.Serialization;

namespace OMS.WMS.Mobile.Domain.Models;

public class InitDeviceLinkResponse
{
    public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.BadRequest;
    public BuildingBlocks.Domain.Models.PersonDeviceDto Mapping { get; set; } = null!;
    [JsonIgnore]
    public Exception? Error { get; set; }
}
