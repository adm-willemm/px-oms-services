using FluentValidation;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class UpdateCaseDetailsValidator : AbstractValidator<UpdateCaseDetailsDto>
    {
        public UpdateCaseDetailsValidator()
        {
            RuleFor(x => x.CaseId)
                .NotNull()
                .NotEmpty()
                .NotEqual(Guid.Empty)
                .WithMessage("CaseId must not be empty or null.");
        }
    }

}
