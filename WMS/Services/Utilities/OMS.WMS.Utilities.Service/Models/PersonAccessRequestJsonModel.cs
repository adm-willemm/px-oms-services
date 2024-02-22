
using System.Text.Json.Serialization;

namespace OMS.WMS.Utilities.Service.Models;

public class PersonAccessRequestJsonModel
{
    /// <summary>
    /// type of person-access update, supports only: company or warehouse
    /// </summary>
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;
    /// <summary>
    /// update action being requested: 0=no action\1=add\-1=remove
    /// </summary>
    [JsonPropertyName("actid")]
    public int ActionId { get; set; } = 0;
    /// <summary>
    /// person for whom access is being modified
    /// </summary>
    [JsonPropertyName("pid")]
    public Guid PersonId { get; set; }
    /// <summary>
    /// list of context id's against which access is being modified: could represent company-id of warehouse-id
    /// </summary>
    [JsonPropertyName("id")]
    public Guid[] AccessList { get; set; } = new Guid[] { };
}
