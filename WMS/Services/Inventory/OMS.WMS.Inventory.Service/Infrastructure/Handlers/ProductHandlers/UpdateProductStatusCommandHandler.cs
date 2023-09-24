using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class UpdateProductStatusCommandHandler : IRequestHandler<UpdateProductStatusCommand, OMSResponse>
{
    private readonly IProductService _productService;

    public UpdateProductStatusCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<OMSResponse> Handle(UpdateProductStatusCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingProduct = context.Items["product"];
         
        if (existingProduct.IsNotNull())
        {
            var mappedProduct = command.UpdateProductInputModel.Adapt((Product)existingProduct);
            operation = await _productService.UpdateProductStatusAsync(mappedProduct);
        }
        return OMSResponse.UpdateResponse(operation); 
    }  
}