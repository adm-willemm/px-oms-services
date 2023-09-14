using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;

public class DeleteProductCommand : IRequest<OMSResponse>
{
    public DeleteProductInputModel DeleteProductInputModel { get; }

    public DeleteProductCommand(DeleteProductInputModel model)
    {
        DeleteProductInputModel = model;
    }
}
