namespace OMS.WMS.Company.Service.Query.Contacts;

public record GetAllAddressesQuery(int Page, int PageSize) : IRequest<OMSResponse>;