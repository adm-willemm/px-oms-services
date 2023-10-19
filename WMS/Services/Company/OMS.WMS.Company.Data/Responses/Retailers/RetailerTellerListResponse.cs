using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Company.Data.Responses.Retailers;

public record RetailerTellerListResponse : PageDetails
{
    public List<RetailerTellerDto> Tellers { get; set; }
}