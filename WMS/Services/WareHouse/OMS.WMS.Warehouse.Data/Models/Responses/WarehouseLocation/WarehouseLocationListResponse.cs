using BuildingBlocks.Domain.Models.Response;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Warehouse.Data.Models.Responses.WarehouseLocation;

public record WarehouseLocationListResponse : PageDetails
{
    public List<WarehouseLocationDto> WarehouseLocations { get; set; }
}
