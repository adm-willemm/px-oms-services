using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Commands.InventoryCommands;

public class UpdateInventoryCommand : IRequest<OMSResponse>
{
    public UpdateInventoryInputModel UpdateInventoryInputModel { get; }

    public UpdateInventoryCommand(UpdateInventoryInputModel model)
    {
        UpdateInventoryInputModel = model;
    }
}
