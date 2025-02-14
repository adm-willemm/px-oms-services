namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmJobCard;

public record GetAllJobCardDocumentsByIdQuery(Guid Id) : IRequest<OMSResponse> { }
