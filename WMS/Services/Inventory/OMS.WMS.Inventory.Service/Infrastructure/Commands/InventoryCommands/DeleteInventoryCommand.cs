using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Commands.InventoryCommands;

public class DeleteInventoryCommand : IRequest<OMSResponse>
{
    public DeleteInventoryInputModel DeleteInventoryInputModel { get; }

    public DeleteInventoryCommand(DeleteInventoryInputModel model)
    {
        DeleteInventoryInputModel = model;
    }
}
