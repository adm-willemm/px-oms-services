using BuildingBlocks.Domain.Models;
using BuildingBlocks.Domain.Models.Response;

namespace OMS.WMS.CaseManagement.Service.Models.Output;

public record TotalCrmCaseStatusCountResponse
{
    public int ClosedCount { get; set; }

    public int OpenCount { get; set; }

    public int NewCount { get; set; }

    public int UpdatedCount { get; set; }

    public int OverdueCount { get; set; }

    public int AssignedCount { get; set; }

    public int ResolvedCount { get; set; }

    public List<CrmCaseStatusCountResponse> CrmCaseStatusCountResponses { get; set; } = new List<CrmCaseStatusCountResponse>();
}
