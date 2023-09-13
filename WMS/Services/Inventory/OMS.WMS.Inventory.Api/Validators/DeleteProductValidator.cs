using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Inventory.Api.Request;

namespace OMS.WMS.Inventory.Api.Validators
{
    public class DeleteProductValidator : AbstractValidator<DeleteProductRequest>
    {
        public DeleteProductValidator()
        {
            RuleFor(x => x.ProductId)
                .NotEmpty().WithMessage("Product Id is required.")
                .Must(v => v.IsNotEmpty()).WithMessage("Product Id cannot be empty.");
        }
    }
}
