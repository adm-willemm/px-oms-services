namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public record GetTotalAssignedJobCardsToFAByIdQuery(Guid assignedToFAId) : IRequest<OMSResponse> { }
