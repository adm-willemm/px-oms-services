
using System.Net;
using System.Text.Json.Serialization;

namespace OMS.WMS.Mobile.Domain.Models;

public class CompleteLinkResponse
{
    public bool Response { get; set; } = false;
    public HttpStatusCode StatusCode { get; set; } = HttpStatusCode.BadRequest;
    [JsonIgnore]
    public Exception? Error { get; set; }
}
