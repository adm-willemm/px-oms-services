using OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.ProductHandlers;

public class CreateCompositeInventoryCommandHandler : IRequestHandler<CreateCompositeInventoryCommand, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public CreateCompositeInventoryCommandHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(CreateCompositeInventoryCommand command, CancellationToken cancellationToken)
    {
        var operation = await ((command.IsParent)? _inventoryService.CreateParentCompositeInventoryAsync(command.ParentProductId, command.ChildProductId) :
                                                 _inventoryService.CreateChildCompositeInventoryAsync(command.ChildProductId, command.ParentProductId));

        return OMSResponse.CreateResponse(operation);
    }
}