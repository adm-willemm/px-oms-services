using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class CreateCompositeProductCommandHandler : IRequestHandler<CreateCompositeProductCommand, OMSResponse>
{
    private readonly IProductService _productService;

    public CreateCompositeProductCommandHandler(IProductService productService)
    {
        _productService = productService;
    }

    public async Task<OMSResponse> Handle(CreateCompositeProductCommand command, CancellationToken cancellationToken)
    {
        var operation = await ((command.IsParent)? _productService.CreateParentCompositeProductAsync(command.ParentProductId, command.ChildProductId) :
                                                 _productService.CreateChildCompositeProductAsync(command.ChildProductId, command.ParentProductId));

        return OMSResponse.CreateResponse(operation);
    }
}