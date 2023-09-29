using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.CaseManagement.Api.Request;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class DeleteCaseNoteValidator : AbstractValidator<DeleteCaseNoteRequest>
    {
        public DeleteCaseNoteValidator()
        {
            RuleFor(x => x.NoteId)
                .NotEmpty().WithMessage("Case Note Id is required.")
                .Must(v => v.IsNotEmpty()).WithMessage("Note Id cannot be empty.");
        }
    }
}
