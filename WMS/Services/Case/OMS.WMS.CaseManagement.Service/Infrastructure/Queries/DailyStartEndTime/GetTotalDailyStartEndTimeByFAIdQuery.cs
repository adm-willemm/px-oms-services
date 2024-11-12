namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public record GetTotalDailyStartEndTimeByFAIdQuery(Guid assignedToFAId) : IRequest<OMSResponse> { }
