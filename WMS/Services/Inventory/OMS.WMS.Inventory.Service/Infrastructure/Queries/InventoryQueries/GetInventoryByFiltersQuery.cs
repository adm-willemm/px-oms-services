using OMS.WMS.Inventory.Service.Models;
using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.InventoryQueries;

public record GetInventoryByFiltersQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.InventoryFilter Filter) : IRequest<OMSResponse> { }
