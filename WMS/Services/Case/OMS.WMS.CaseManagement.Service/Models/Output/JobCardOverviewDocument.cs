
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.CaseManagement.Service.Models.Output;

public record JobCardOverviewDocument
{
    public Guid JobCardActivityItemId { get; set; } = Guid.Empty;

    public string Base64Document { get; set; }

    public string Description { get; set; } = string.Empty;

    public string Section { get; set; } = string.Empty;
}
