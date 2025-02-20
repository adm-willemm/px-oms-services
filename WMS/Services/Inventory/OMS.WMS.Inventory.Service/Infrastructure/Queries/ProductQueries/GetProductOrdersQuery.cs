using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries
{
    public record GetOrdersQuery : IRequest<List<OrderDto>>
    {
    }
}
