using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Inventory.Api.Request;

namespace OMS.WMS.Inventory.Api.Validators
{
    public class DeleteInventoryValidator : AbstractValidator<DeleteInventoryRequest>
    {
        public DeleteInventoryValidator()
        {
            RuleFor(x => x.InventoryId)
                .NotEmpty().WithMessage("Inventory Id is required.")
                .Must(v => v.IsNotEmpty()).WithMessage("Inventory Id cannot be empty.");
        }
    }
}
