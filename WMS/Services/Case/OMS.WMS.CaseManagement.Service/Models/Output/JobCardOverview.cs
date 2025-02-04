
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;

namespace OMS.WMS.CaseManagement.Service.Models.Output;

public record JobCardOverview
{
    public JobCardOutputModel JobCard { get; set; } = new JobCardOutputModel();

    public List<JobCardActivityItemResponse> JobCardActivityItemResponses { get; set; } = new List<JobCardActivityItemResponse>();

    public JobCardActivity JobCardActivity { get; set; } = new JobCardActivity();

    public List<JobCardAuditWithStatusChangesResponse> JobCardAudit { get; set; } = new List<JobCardAuditWithStatusChangesResponse>();

    public CRMCase JobCardCase { get; set; } = new CRMCase();

    public int TotalKmTravelled { get; set; }

    public List<JobCardOverviewDocument> JobCardOverviewDocuments { get; set; } = new List<JobCardOverviewDocument>();

}
