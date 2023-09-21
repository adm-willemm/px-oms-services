using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.Inventory.Api.Request;

namespace OMS.WMS.Inventory.Api.Validators
{
    public class UpdateProductStatusValidator : AbstractValidator<ProductStatusRequest>
    {
        public UpdateProductStatusValidator() 
        { 
            RuleFor(x => x.ProductId)
                   .NotEmpty().WithMessage("Product Id is required.")
                   .Must(v => v.IsNotEmpty()).WithMessage("Product Id cannot be empty.");

            RuleFor(request => request.ProductStatusId)
                .Must(a => a.IsValidEnumValue()).WithMessage("Invalid ProductStatus value.")
                .IsInEnum().WithMessage("ProductStatus is not valid.");
        }
    }
}
