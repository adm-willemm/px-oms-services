namespace OMS.WMS.Utilities.Service.Query;

public record GetDocumentsByRefNoQuery(Guid referenceNo) : IRequest<OMSResponse>;