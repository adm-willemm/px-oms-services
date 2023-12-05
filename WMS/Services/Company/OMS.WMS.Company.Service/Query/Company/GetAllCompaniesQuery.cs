
namespace OMS.WMS.Company.Service.Query.Company;

public record GetAllCompaniesQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetCompaniesFilter Filter) : IRequest<OMSResponse> { }
