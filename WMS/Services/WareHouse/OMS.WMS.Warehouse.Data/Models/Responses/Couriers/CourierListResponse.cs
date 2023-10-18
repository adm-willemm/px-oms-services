using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Warehouse.Data.Models.Responses.Couriers;

public record CourierListResponse : PageDetails
{
    public List<CourierDto> Couriers { get; set; }
}