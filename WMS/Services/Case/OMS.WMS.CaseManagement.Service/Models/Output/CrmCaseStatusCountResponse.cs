using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.CaseManagement.Service.Models.Output;

public record CrmCaseStatusCountResponse
{
    public int ClosedCount { get; set; }

    public int OpenCount { get; set; }

    public int UpdatedCount { get; set; }
}
