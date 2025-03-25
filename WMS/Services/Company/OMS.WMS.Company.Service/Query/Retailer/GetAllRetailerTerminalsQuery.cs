
namespace OMS.WMS.Company.Service.Query.Company;

public record GetAllRetailerTerminalsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.GetRetailerTerminalsFilter Filter) : IRequest<OMSResponse> { }
