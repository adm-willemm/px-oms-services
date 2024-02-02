using OMS.WMS.Inventory.Service.Models.Input;

namespace OMS.WMS.Inventory.Service.Infrastructure.Commands.ProductCommands;

public class CreateCompositeInventoryCommand : IRequest<OMSResponse>
{
    public Guid ParentProductId { get; }
    public Guid ChildProductId { get; }

    public bool IsParent { get; }

    public CreateCompositeInventoryCommand(Guid parentProductId, Guid childProductId, bool isParent)
    {
        ParentProductId = parentProductId;
        ChildProductId = childProductId;
        IsParent = isParent;
    }
}
