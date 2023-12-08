
namespace OMS.WMS.Company.Service.Query.Contacts;

public record GetAllRegionsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetRegionsFilter Filter) : IRequest<OMSResponse> { }