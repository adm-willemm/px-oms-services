namespace OMS.WMS.Retailer.Service.Query.Contacts;

public record GetAllAddressesQuery(int Page, int PageSize) : IRequest<OMSResponse>;