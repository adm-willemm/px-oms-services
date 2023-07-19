using OMS.WMS.CaseManagement.Api.DTO.Request;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Validators
{
    public class UpdateCaseDetailsValidator : AbstractValidator<UpdateCaseDetailsDto>
    {
        public UpdateCaseDetailsValidator()
        {
            RuleFor(x => x.CaseId).NotEmpty();
        }
    }
}
