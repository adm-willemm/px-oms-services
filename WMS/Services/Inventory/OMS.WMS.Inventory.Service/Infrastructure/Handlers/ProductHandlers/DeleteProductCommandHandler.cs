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
        var operation = await _productService.UpdateProductAsync(command.DeleteProductInputModel.Adapt<Product>());

        return OMSResponse.CreateResponse(operation);
    }
}