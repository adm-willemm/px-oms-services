namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;

public record GetProductByIdQuery : IRequest<OMSResponse>
{
    public Guid ProductId { get; set; }

    public GetProductByIdQuery(Guid productId) 
    {
        ProductId = productId;
    }
}
