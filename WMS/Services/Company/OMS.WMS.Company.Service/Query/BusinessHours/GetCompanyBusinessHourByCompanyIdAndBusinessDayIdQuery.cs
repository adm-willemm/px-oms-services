namespace OMS.WMS.Company.Service.Query.Contacts;

public record GetCompanyBusinessHourByCompanyIdAndBusinessDayIdQuery(Guid CompanyId, int BusinessDayId) : IRequest<OMSResponse>;
