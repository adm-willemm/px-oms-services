using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Commands.InventoryCommands;

public class UpdateInventoryStatusCommand : IRequest<OMSResponse>
{
    public InventoryStatusInputModel UpdateInventoryInputModel { get; }

    public UpdateInventoryStatusCommand(InventoryStatusInputModel model)
    {
        UpdateInventoryInputModel = model;
    }
}
