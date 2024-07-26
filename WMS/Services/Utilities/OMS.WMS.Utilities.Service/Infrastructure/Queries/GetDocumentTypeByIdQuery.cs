namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetDocumentTypeByIdQuery(int Id) : IRequest<OMSResponse>;
