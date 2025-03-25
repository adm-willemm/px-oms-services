
namespace OMS.WMS.Company.Service.Query.Contacts;

public record GetAllPersonsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, BuildingBlocks.Domain.Filters.GetPersonsFilter Filter) : IRequest<OMSResponse> { }