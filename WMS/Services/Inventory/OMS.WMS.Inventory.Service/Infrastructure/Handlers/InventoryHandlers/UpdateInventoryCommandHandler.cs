using OMS.WMS.Inventory.Service.Infrastructure.Commands.InventoryCommands;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.InventoryHandlers;
using BuildingBlocks.Domain.Entities;

public class UpdateInventoryCommandHandler : IRequestHandler<UpdateInventoryCommand, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public UpdateInventoryCommandHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(UpdateInventoryCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();

        var existingInventory = await _inventoryService.GetInventoryByIdAsync(command.UpdateInventoryInputModel.InventoryId);

        if (existingInventory.IsNotNull())
        {
            var mappedInventory = command.UpdateInventoryInputModel.Adapt((Inventory)existingInventory);

            operation = await _inventoryService.UpdateInventoryAsync(mappedInventory);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}