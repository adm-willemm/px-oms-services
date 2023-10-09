namespace OMS.WMS.Company.Service.Query.Contacts;

public record GetAddressByIdQuery(Guid AddressId) : IRequest<OMSResponse>;
