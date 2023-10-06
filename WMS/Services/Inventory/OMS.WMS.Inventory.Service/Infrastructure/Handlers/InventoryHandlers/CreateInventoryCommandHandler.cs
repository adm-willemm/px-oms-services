using OMS.WMS.Inventory.Service.Infrastructure.Commands.InventoryCommands;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.InventoryHandlers;
using BuildingBlocks.Domain.Entities;

public class CreateInventoryCommandHandler : IRequestHandler<CreateInventoryCommand, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public CreateInventoryCommandHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(CreateInventoryCommand command, CancellationToken cancellationToken)
    {
        var operation = await _inventoryService.CreateInventoryAsync(command.CreateInventoryInputModel.Adapt<Inventory>());

        return OMSResponse.CreateResponse(operation);
    }
}