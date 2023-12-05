using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.IdentityModel.Tokens;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class AssignCaseToUserValidator : AbstractValidator<AssignCaseToUserRequest>
    {
        public AssignCaseToUserValidator()
        { 
            RuleFor(x => x.CaseId)
                .NotEmpty().WithMessage("Invalid CaseId.")
                .Must(v => v.IsNotNull()).WithMessage("Invalid CaseId.");

            RuleFor(x => x.AssignToUserId)
                .NotEmpty().WithMessage("User Id is required.")
                .When(x => x.AssignToUserId.IsNullOrEmpty());
        }
    }

}
