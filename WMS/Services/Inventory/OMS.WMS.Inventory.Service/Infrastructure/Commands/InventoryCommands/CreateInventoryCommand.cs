using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Commands.InventoryCommands;

public class CreateInventoryCommand : IRequest<OMSResponse>
{
    public CreateInventoryInputModel CreateInventoryInputModel { get; }

    public CreateInventoryCommand(CreateInventoryInputModel model)
    {
        CreateInventoryInputModel = model;
    }
}
