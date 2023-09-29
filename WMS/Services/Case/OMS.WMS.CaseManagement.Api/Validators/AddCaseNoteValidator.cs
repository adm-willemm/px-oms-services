using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.CaseManagement.Api.Request;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class AddCaseNoteValidator : AbstractValidator<AddCaseNoteRequest>
    {
        public AddCaseNoteValidator()
        {
            RuleFor(x => x.CaseId).NotEmpty().Must(v => v.IsNotEmpty()).WithMessage("Invalid CaseId.");

            RuleFor(x => x.Note)
                .NotEmpty().WithMessage("Note is required.")
                .MaximumLength(500).WithMessage("Note must not exceed 500 characters.")
                .Must(v => v.IsNotNullOrEmpty()).WithMessage("Note cannot be empty spaces.");
        }
    }
}
