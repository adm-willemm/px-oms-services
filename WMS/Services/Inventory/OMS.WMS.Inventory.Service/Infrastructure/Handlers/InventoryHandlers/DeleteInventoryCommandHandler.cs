using OMS.WMS.Inventory.Service.Infrastructure.Commands.InventoryCommands;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.InventoryHandlers;
using BuildingBlocks.Domain.Entities;

public class DeleteInventoryCommandHandler : IRequestHandler<DeleteInventoryCommand, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public DeleteInventoryCommandHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(DeleteInventoryCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingInventory = context.Items["inventory"];

        if (existingInventory.IsNotNull())
        {
            var inventory = (Inventory)existingInventory;
            inventory.IsDeleted = true;
            inventory.IsActive = false;
            operation = await _inventoryService.DeleteInventoryAsync(inventory);
        }
        return OMSResponse.DeleteResponse(operation);
    }
}