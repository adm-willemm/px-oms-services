using OMS.WMS.Uom.Api.Request;

namespace OMS.WMS.Uom.Api.Validators
{
    public class UpdateUomValidator : AbstractValidator<UpdateUomRequest>
    {
        public UpdateUomValidator()
        {
            RuleFor(x => x.UomId)
                   .NotEmpty().WithMessage("Uom Id is required.");
        }
    }
}
