using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.Company.Data.Responses.Retailers;

public record RetailerTerminalTellerCountResponse
{
    public int TerminalCount { get; set; }

    public int TellerCount { get; set; }
}
