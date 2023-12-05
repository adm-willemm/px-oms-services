using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Company.Data.Responses.Provinces;

public record ProvinceListResponse : PageDetails
{
    public List<ProvinceDto> Provinces { get; set; }
}