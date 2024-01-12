using BuildingBlocks.Domain.Enums;
using OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;
using OMS.WMS.CaseManagement.Service.Models.Output;

namespace OMS.WMS.CaseManagement.Api.Request;


public record CreateJobCardRequest
{
    public Guid CRMCaseId { get; set; }
    public int JobCardTypeId { get; set; }
    public Guid? AssignedToId { get; set; }
    public CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }
}

public record UpdateJobCardRequest
{
    public Guid? JobCardId { get; set; } 
    public JobCardStatusEnum CurrentStatusId { get; set; }
    public CrmJobCardOperatingTimeRequest? JobCardOperatingTime { get; set; }

    public Guid? AssignedToId { get; set; }

    public int JobCardTypeId { get; set; }

    public CrmJobCardCaseDetail? JobCardCaseDetail { get; set; }
}

public record CrmJobCardOperatingTimeRequest 
{
    public string? OdometerReading { get; set; }
    public string? GPSCoOrdinates { get; set; }
}
public record DeleteJobCardRequest
{
    public Guid? JobCardIdId { get; set; } 
}