using BuildingBlocks.Domain.Models;

namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries
{
    public record GetProdutcListQuery() : IRequest<List<ProductDto>>
    {
    }
}
