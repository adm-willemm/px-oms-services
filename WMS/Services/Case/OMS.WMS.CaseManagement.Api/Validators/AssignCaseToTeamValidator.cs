using BuildingBlocks.Infrastructure.ExtensionsManager;
using Microsoft.IdentityModel.Tokens;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class AssignCaseToTeamValidator : AbstractValidator<AssignCaseToTeamRequest>
    {
        public AssignCaseToTeamValidator()
        { 
            RuleFor(x => x.CaseId)
                .NotEmpty().WithMessage("Invalid CaseId.")
                .Must(v => v.IsNotNull()).WithMessage("Invalid CaseId.");

            RuleFor(x => x.AssignToTeamId)
                .NotEmpty().WithMessage("Team Id is required.")
                .When(x => x.AssignToTeamId.IsNullOrEmpty());
        }
    }

}
