namespace OMS.WMS.Retailer.Service.Query.Company;

public record GetCompanyByIdQuery(Guid Id) : IRequest<OMSResponse> { }