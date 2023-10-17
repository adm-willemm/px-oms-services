using OMS.WMS.CaseManagement.Service.Models.Output;

namespace OMS.WMS.JobCardManagement.Api.Request;


public record CreateJobCardRequest
{
    public Guid CRMCaseId { get; set; }
    public int JobCardTypeId { get; set; }
    public int CurrentStatusId { get; set; }
    public Guid? AssignedToId { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset Created { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? ModifiedBy { get; set; }
    public CrmJobCardStatus? CurrentStatus { get; set; }
    public CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }
    public CrmJobCardType? JobCardType { get; set; }
}

public record UpdateJobCardRequest
{
    public Guid Id { get; set; }
    public Guid CRMCaseId { get; set; }
    public int JobCardTypeId { get; set; }
    public int CurrentStatusId { get; set; }
    public Guid? AssignedToId { get; set; }
    public bool IsDeleted { get; set; }
    public bool IsActive { get; set; }
    public DateTimeOffset Created { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTimeOffset? Modified { get; set; }
    public Guid? ModifiedBy { get; set; }
    public CrmJobCardStatus? CurrentStatus { get; set; }
    public CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }
    public CrmJobCardType? JobCardType { get; set; }
}

public record DeleteJobCardRequest
{
    public Guid? JobCardIdId { get; set; } 
}