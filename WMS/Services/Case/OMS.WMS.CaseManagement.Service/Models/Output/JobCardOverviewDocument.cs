
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.CaseManagement.Service.Models.Output;

public record JobCardOverviewDocument
{
    public Guid JobCardActivityItemId { get; set; }

    public string Base64Document { get; set; }
}
