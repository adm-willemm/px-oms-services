using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.IdentityModel.Tokens;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class CancelCaseValidator : AbstractValidator<CancelCaseRequest>
    {
        public CancelCaseValidator()
        { 
            RuleFor(x => x.CaseId)
                .NotEmpty().WithMessage("Invalid CaseId.")
                .Must(v => v.IsNotNull()).WithMessage("Invalid CaseId.");

            RuleFor(x => x.ResolutionTypeId)
                .NotEmpty().WithMessage("Resolution Type is required.")
                .Must(v => v.IsNotNull()).WithMessage("Invalid ResolutionTypeId.");
        }
    }

}
