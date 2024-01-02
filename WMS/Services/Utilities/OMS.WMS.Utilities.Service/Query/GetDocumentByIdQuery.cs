namespace OMS.WMS.Utilities.Service.Query;

public record GetDocumentByIdQuery(Guid documentId) : IRequest<OMSResponse>;