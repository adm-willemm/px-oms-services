
namespace OMS.WMS.Company.Service.Query.Company;

public record GetAddressesQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetAddressesFilter Filter) : IRequest<OMSResponse> { }