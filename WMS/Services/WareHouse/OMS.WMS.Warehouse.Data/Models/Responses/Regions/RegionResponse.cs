using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Warehouse.Data.Models.Responses.Regions;

public record RegionResponse : PageDetails
{
    public List<RegionDto> Regions { get; set; }
}