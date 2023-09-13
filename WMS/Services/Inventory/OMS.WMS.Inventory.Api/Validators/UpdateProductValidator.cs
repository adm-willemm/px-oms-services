using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Inventory.Api.Request;

namespace OMS.WMS.Inventory.Api.Validators
{
    public class UpdateProductValidator : AbstractValidator<UpdateProductRequest>
    {
        public UpdateProductValidator()
        {
            RuleFor(x => x.ProductId)
                   .NotEmpty().WithMessage("Product Id is required.")
                   .Must(v => v.IsNotEmpty()).WithMessage("Product Id cannot be empty.");
        }
    }
}
