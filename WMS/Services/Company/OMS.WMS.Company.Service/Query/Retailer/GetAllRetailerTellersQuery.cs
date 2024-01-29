
namespace OMS.WMS.Company.Service.Query.Company;

public record GetAllRetailerTellersQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetRetailerTellersFilter Filter) : IRequest<OMSResponse> { }
