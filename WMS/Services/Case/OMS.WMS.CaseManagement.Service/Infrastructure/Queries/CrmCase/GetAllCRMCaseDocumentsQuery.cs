
namespace OMS.WMS.CaseManagement.Service.Infrastructure.Queries.CrmCase;

public record GetAllCRMCaseDocumentsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Filters.GetCRMDocumentFilter Filter) : IRequest<OMSResponse> { }
