using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Inventory.Api.Request;

namespace OMS.WMS.Inventory.Api.Validators
{
    public class UpdateInventoryStatusValidator : AbstractValidator<InventoryStatusRequest>
    {
        public UpdateInventoryStatusValidator()
        {
            RuleFor(x => x.InventoryId)
                   .NotEmpty().WithMessage("Inventory Id is required.")
                   .Must(v => v.IsNotEmpty()).WithMessage("Inventory Id cannot be empty.");

            RuleFor(request => request.InventoryStatusId)
                .Must(a => a.IsValidEnumValue()).WithMessage("Invalid InventoryStatus value.")
                .IsInEnum().WithMessage("InventoryStatus is not valid.");
        }
    }
}
