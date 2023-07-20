using OMS.WMS.CaseManagement.Api.DTO.Request;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Validators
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
