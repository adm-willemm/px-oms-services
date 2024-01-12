using OMS.WMS.Inventory.Service.Models;
using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;

public record GetProductsByFiltersQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Models.Filters.GetProductsFilter Filter) : IRequest<OMSResponse> { }
