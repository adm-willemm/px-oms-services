using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class DeleteProductCommandHandler : IRequestHandler<DeleteProductCommand, OMSResponse>
{
    private readonly IProductService _productService;

    public DeleteProductCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<OMSResponse> Handle(DeleteProductCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingProduct = context.Items["product"];

        if (existingProduct.IsNotNull())
        {
            var product = (Product)existingProduct;
            product.IsDeleted = true;
            product.IsActive = false;
            operation = await _productService.UpdateProductAsync(product);
        }
        return OMSResponse.DeleteResponse(operation);
    }
}