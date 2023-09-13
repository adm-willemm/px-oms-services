using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;

public class UpdateProductCommand : IRequest<OMSResponse>
{
    public UpdateProductInputModel UpdateProductInputModel { get; }

    public UpdateProductCommand(UpdateProductInputModel model)
    {
        UpdateProductInputModel = model;
    }
}
