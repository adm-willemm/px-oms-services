
namespace OMS.WMS.Inventory.Service.Infrastructure.Queries;

public record GetInventoryQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Data.Filters.InventoryFilter filter) : IRequest<OMSResponse> { }
