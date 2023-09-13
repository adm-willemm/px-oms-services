using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, OMSResponse>
{
    private readonly IProductService _productService;

    public CreateProductCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<OMSResponse> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var operation = await _productService.CreateProductAsync(command.CreateProductInputModel.Adapt<Product>());

        return OMSResponse.CreateResponse(operation);
    }
}