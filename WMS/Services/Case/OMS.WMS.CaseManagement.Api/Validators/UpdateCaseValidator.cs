using OMS.WMS.CaseManagement.Api.Request;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class UpdateCaseValidator : AbstractValidator<UpdateCaseRequest>
    {
        public UpdateCaseValidator()
        {
            RuleFor(x => x.CaseId)
                .Must(HaveValidGuidIfNotNull)
                .WithMessage("Invalid Case Id");
        }

        private static bool HaveValidGuidIfNotNull(Guid? guid)
        {
            return guid == null || Guid.TryParse(guid.ToString(), out _);
        }
    }
}
