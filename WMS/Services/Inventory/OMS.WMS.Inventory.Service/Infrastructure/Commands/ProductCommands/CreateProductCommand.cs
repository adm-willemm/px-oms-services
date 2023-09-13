using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;

public class CreateProductCommand : IRequest<OMSResponse>
{
    public CreateProductInputModel CreateProductInputModel { get; }

    public CreateProductCommand(CreateProductInputModel model)
    {
        CreateProductInputModel = model;
    }
}
