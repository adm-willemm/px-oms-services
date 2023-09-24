using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;

public class UpdateProductStatusCommand : IRequest<OMSResponse>
{
    public ProductStatusInputModel UpdateProductInputModel { get; } 

    public UpdateProductStatusCommand(ProductStatusInputModel model)
    {
        UpdateProductInputModel = model; 
    }
}
