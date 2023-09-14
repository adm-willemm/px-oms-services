using AutoMapper;
using BuildingBlocks.Infrastructure.Helpers;
using Microsoft.AspNetCore.Http;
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

        var existingProduct = context.Items["product"].Adapt<Product>();
         
        if (existingProduct.IsNotNull())
        {
            existingProduct = command.UpdateProductInputModel.Adapt(existingProduct); 
            operation = await _productService.UpdateProductAsync(existingProduct);
        }
        return OMSResponse.UpdateResponse(operation); 
    } 
}