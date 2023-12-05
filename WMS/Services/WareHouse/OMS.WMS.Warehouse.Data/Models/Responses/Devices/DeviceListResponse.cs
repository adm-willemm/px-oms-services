using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Warehouse.Data.Models.Responses.Devices;

public record DeviceListResponse : PageDetails
{
    public List<DeviceDto> Devices { get; set; }
}