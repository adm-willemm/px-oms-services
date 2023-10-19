using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Company.Data.Responses.Retailers;

public record RetailerTerminalListResponse : PageDetails
{
    public List<RetailerTerminalDto> Terminals { get; set; }
}
