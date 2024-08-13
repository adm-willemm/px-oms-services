
using BuildingBlocks.Domain.Entities;

namespace BuildingBlocks.Domain.Models.Response;

public class JobCardAuditWithStatusChangesResponse
{
    public JobCardAudit JobCardAudit { get; set; }
    public JobCardStatusChange? JobCardStatusChange { get; set; }
}
