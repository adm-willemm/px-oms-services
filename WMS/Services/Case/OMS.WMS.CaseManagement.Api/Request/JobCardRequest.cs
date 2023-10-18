using OMS.WMS.CaseManagement.Service.Models.Input;
using OMS.WMS.CaseManagement.Service.Models.Output;

namespace OMS.WMS.JobCardManagement.Api.Request;


public record CreateJobCardRequest
{
    public Guid CRMCaseId { get; set; }
    public int JobCardTypeId { get; set; }
    public Guid? AssignedToId { get; set; }
    public CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }
}

public record UpdateJobCardRequest
{
    public Guid JobCardId { get; set; } 
    public Guid CRMCaseId { get; set; }
    public int JobCardTypeId { get; set; }
    public int CurrentStatusId { get; set; }
    public Guid? AssignedToId { get; set; }
    public CrmJobCardOperatingTime? JobCardOperatingTime { get; set; }
}

public record DeleteJobCardRequest
{
    public Guid? JobCardIdId { get; set; } 
}