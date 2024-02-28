using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, OMSResponse>
{
    private readonly IProductService _productService;

    public UpdateProductCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<OMSResponse> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingProduct = context.Items["product"];   

        if (existingProduct.IsNotNull())
        {
            var actualProduct = (Product)existingProduct;

            var created = actualProduct.Created;
            var createdBy = actualProduct.CreatedBy;
            var mappedProduct = command.UpdateProductInputModel.Adapt(actualProduct);

            mappedProduct.Created = created;
            mappedProduct.CreatedBy = createdBy;
            mappedProduct.Modified = DateTimeOffset.Now;

            operation = await _productService.UpdateProductAsync(mappedProduct);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}