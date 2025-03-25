using FluentValidation;
using OMS.WMS.Inventory.Api.Request;

namespace OMS.WMS.Inventory.Api.Validators
{
    public class CreateProductValidator : AbstractValidator<CreateProductRequest>
    {
        public CreateProductValidator()
        {
            RuleFor(req => req.ProductCategoryId).GreaterThan(0).WithMessage("ProductCategoryId must be greater than 0.");
            RuleFor(req => req.SupplierId).NotEmpty().NotEqual(Guid.Empty);
            RuleFor(req => req.ProductClassId).GreaterThan(0).WithMessage("ProductClassId must be greater than 0.");
            RuleFor(req => req.ProductTypeId).GreaterThan(0).WithMessage("ProductTypeId must be greater than 0.");
            RuleFor(req => req.Description).NotEmpty().WithMessage("Description is required.");
            RuleFor(req => req.UnitPrice).GreaterThan(0).WithMessage("UnitPrice must be greater than 0.");
            RuleFor(req => req.CurrencyId).GreaterThan(0).WithMessage("Currency is required.");
        }
    }
}
