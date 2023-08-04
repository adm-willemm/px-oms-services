using BuildingBlocks.Infrastructure.ExtensionsManager;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class DeleteCaseNoteValidator : AbstractValidator<DeleteCaseNoteDto>
    {
        public DeleteCaseNoteValidator()
        {
            RuleFor(x => x.NoteId)
                .NotEmpty().WithMessage("CaseNote Id is required.")
                .Must(v => v.IsNotEmpty()).WithMessage("Note cannot be empty spaces.");
        }
    }
}
