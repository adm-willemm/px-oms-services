using BuildingBlocks.Domain;

namespace OMS.WMS.Retailer.Service.Query.Company;

public record GetCompanyByIdQuery(Guid Id) : IRequest<BaseApiResponse<CompanyDto>> { }