using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Queries.ProductQueries;

public record GetProductsByFiltersQuery : IRequest<OMSResponse>
{
    public ProductsFiltersInputModel ProductsFiltersInput { get; }
    public GetProductsByFiltersQuery(ProductsFiltersInputModel model)
    {
        ProductsFiltersInput = model;
    } 
}
