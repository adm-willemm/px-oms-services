using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Warehouse.Data.Models.Responses.Warehouses;

public record WarehouseListResponse : PageDetails
{
    public List<WarehouseResponse> Warehouses { get; set; }
}
