namespace OMS.WMS.Retailer.Service.Query.Contacts;

public record GetAllPersonsByCompanyIdQuery(Guid CompanyId) : IRequest<OMSResponse>;