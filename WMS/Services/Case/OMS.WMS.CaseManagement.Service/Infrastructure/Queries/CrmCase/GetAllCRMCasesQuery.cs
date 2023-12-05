
namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;

public record GetAllCRMCasesQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Filters.GetCRMCasesFilter Filter) : IRequest<OMSResponse> { }
