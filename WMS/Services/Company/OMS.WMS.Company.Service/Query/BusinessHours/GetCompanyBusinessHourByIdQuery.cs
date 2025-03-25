namespace OMS.WMS.Company.Service.Query.Contacts;

public record GetCompanyBusinessHourByIdQuery(int Id) : IRequest<OMSResponse>;
