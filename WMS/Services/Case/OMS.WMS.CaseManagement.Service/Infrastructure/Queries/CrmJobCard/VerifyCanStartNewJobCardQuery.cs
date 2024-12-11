namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public record VerifyCanStartNewJobCardQuery(Guid AssignedToFAId) : IRequest<OMSResponse> { }
