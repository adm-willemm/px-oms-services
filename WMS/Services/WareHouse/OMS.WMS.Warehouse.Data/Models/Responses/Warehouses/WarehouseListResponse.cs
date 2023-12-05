using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Warehouse.Data.Models.Responses.Warehouses;

public record WarehouseListResponse : PageDetails
{
    public List<WarehouseDto> Warehouses { get; set; }
}
