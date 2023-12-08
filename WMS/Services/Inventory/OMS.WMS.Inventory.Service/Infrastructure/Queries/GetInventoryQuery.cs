
namespace OMS.WMS.Inventory.Service.Infrastructure.Queries;

public record GetInventoryQuery(BuildingBlocks.Domain.Models.PaginationModel pagination, Models.InventoryFilter filter) : IRequest<OMSResponse> { }
