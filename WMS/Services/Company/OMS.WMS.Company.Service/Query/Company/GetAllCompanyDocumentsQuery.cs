
namespace OMS.WMS.Company.Service.Query.Company;

public record GetAllCompanyDocumentsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetCompanyDocumentsFilter Filter) : IRequest<OMSResponse> { }
