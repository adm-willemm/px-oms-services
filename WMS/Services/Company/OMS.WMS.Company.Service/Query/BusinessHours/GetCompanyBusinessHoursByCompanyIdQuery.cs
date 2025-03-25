namespace OMS.WMS.Company.Service.Query.Contacts;

public record GetCompanyBusinessHoursByCompanyIdQuery(Guid CompanyId) : IRequest<OMSResponse>;
