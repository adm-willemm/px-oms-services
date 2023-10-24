using OMS.WMS.Uom.Api.Request;

namespace OMS.WMS.Uom.Api.Validators
{
    public class CreateUomValidator : AbstractValidator<CreateUomRequest>
    {
        public CreateUomValidator()
        {
            RuleFor(req => req.UOMCategoryId).GreaterThan(0).WithMessage("UOMCategoryId must be greater than 0.");
            RuleFor(req => req.Description).NotEmpty().WithMessage("Description is required.");
        } 
    }
}
