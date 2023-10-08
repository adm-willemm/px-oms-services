namespace OMS.WMS.Company.Service.Query.Contacts;

public record GetAllPersonsByCompanyIdQuery(Guid CompanyId, int Page, int PageSize) : IRequest<OMSResponse>;