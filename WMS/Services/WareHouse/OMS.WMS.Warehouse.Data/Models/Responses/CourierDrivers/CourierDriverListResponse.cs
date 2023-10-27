using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Warehouse.Data.Models.Responses.CourierDrivers;

public record CourierDriverListResponse : PageDetails
{
    public List<CourierDriverDto> CourierDrivers { get; set; }
}
