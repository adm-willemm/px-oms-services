namespace OMS.WMS.Retailer.Service.Query.Contacts;

public record GetAddressByIdQuery(Guid AddressId) : IRequest<OMSResponse>;
