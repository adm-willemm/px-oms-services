using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Company.Data.Responses.Regions;

public record RegionListResponse : PageDetails
{
    public List<RegionDto> Regions { get; set; }
}