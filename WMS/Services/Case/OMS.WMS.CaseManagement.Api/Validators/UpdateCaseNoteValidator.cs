using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.CaseManagement.Api.Request;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class UpdateCaseNoteValidator : AbstractValidator<UpdateCaseNoteRequest>
    {
        public UpdateCaseNoteValidator()
        {
            RuleFor(x => x.NoteId).NotEmpty().Must(v => v.IsNotEmpty()).WithMessage("Invalid CaseId.");

            RuleFor(x => x.Note)
                .NotEmpty().WithMessage("Note is required.")
                .MaximumLength(500).WithMessage("Note must not exceed 500 characters.")
                .Must(v => v.IsNotNullOrEmpty()).WithMessage("Note cannot be empty spaces.");
        }
    }
}
