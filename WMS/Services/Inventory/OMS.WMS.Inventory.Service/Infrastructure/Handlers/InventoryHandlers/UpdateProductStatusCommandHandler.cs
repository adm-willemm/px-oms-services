using OMS.WMS.Inventory.Service.Infrastructure.Commands.InventoryCommands;

namespace OMS.WMS.Inventory.Service.Infrastructure.Handlers.InventoryHandlers;
using BuildingBlocks.Domain.Entities;

public class UpdateInventoryStatusCommandHandler : IRequestHandler<UpdateInventoryStatusCommand, OMSResponse>
{
    private readonly IInventoryService _inventoryService;

    public UpdateInventoryStatusCommandHandler(IInventoryService inventoryService)
    {
        _inventoryService = inventoryService;
    }

    public async Task<OMSResponse> Handle(UpdateInventoryStatusCommand command, CancellationToken cancellationToken)
    {
        SpResponse operation = new();
        HttpContext context = HttpContextHelper.Current;

        var existingInventory = context.Items["inventory"];

        if (existingInventory.IsNotNull())
        {
            var mappedInventory = command.UpdateInventoryInputModel.Adapt((Inventory)existingInventory);
            operation = await _inventoryService.UpdateInventoryStatusAsync(mappedInventory);
        }
        return OMSResponse.UpdateResponse(operation);
    }
}