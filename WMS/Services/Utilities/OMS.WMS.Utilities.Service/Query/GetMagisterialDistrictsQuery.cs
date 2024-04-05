namespace OMS.WMS.Utilities.Service.Query;

public record GetMagisterialDistrictsQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, BuildingBlocks.Domain.Filters.GetMagisterialDistrictsFilter Filter) : IRequest<OMSResponse>;