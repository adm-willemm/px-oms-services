
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.FleetManagement.Service.Models.Output;

public record FleetManagementOverview
{
    public string Type { get; set; } = string.Empty;

    public string Driver { get; set; } = string.Empty;

    public string Vehicle { get; set; } = string.Empty;

    public string Region { get; set; } = string.Empty;

    public string CountryCurrencyCode { get; set; } = string.Empty;

    public string CountryCode { get; set; } = string.Empty;

    public DateTimeOffset? DateFrom { get; set; }

    public DateTimeOffset? DateTo { get; set; }

    public List<vwFleetManagement> Fleet { get; set; } = new List<vwFleetManagement>();

}
