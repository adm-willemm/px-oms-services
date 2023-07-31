namespace OMS.WMS.Retailer.Service.Query.Company;

public record GetAllCompaniesQuery(int Page, int PageSize) : IRequest<OMSResponse> { }