namespace OMS.WMS.Retailer.Service.Query.Contacts;

public record GetSinglePersonByIdQuery(Guid PersonId) : IRequest<OMSResponse>;