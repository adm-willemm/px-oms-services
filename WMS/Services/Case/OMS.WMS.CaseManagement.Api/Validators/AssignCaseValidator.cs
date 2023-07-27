using BuildingBlocks.Infrastructure.ExtensionsManager;
using FluentValidation;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class AssignCaseValidator : AbstractValidator<AssignCaseDto>
    {
        public AssignCaseValidator()
        {
            RuleFor(x => x.CaseId).NotEmpty().Must(v => v.IsNotNull()).WithMessage("Invalid CaseId.");

            RuleFor(x => x.AssignToTeamId)
                .NotEmpty().WithMessage("Team Id is required.")
                .Must(v => v.IsNotNullOrEmpty()).WithMessage("Please provide a valid Crm Team Id.");

            RuleFor(x => x.AssignToUserId)
                .NotEmpty().WithMessage("User Id is required.")
                .Must(v => v.IsNotNullOrEmpty()).WithMessage("Please provide a valid User Id.");
        }
    }
}
