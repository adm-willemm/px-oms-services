namespace OMS.WMS.Utilities.Service.Infrastructure.Queries;

public record GetDocumentCategoryByIdQuery(int Id) : IRequest<OMSResponse>;
