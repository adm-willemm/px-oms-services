using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Inventory.Api.Request;

namespace OMS.WMS.Inventory.Api.Validators
{
    public class UpdateInventoryValidator : AbstractValidator<UpdateInventoryRequest>
    {
        public UpdateInventoryValidator()
        {
            RuleFor(x => x.InventoryId)
                   .NotEmpty().WithMessage("Inventory Id is required.")
                   .Must(v => v.IsNotEmpty()).WithMessage("Inventory Id cannot be empty.");
        }
    }
}
