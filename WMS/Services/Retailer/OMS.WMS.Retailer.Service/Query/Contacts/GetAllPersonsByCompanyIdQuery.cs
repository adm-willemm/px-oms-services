namespace OMS.WMS.Retailer.Service.Query.Contacts;

public record GetAllPersonsByCompanyIdQuery(Guid CompanyId, int Page, int PageSize) : IRequest<OMSResponse>;