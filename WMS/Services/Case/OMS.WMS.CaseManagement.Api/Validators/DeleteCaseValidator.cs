using BuildingBlocks.Infrastructure.ExtensionsManager;
using OMS.WMS.CaseManagement.Api.Request;

namespace OMS.WMS.CaseManagement.Api.Validators
{
    public class DeleteCaseValidator : AbstractValidator<DeleteCaseRequest>
    {
        public DeleteCaseValidator()
        {
            RuleFor(x => x.CaseId)
                .NotEmpty().WithMessage("Case Id is required.")
                .Must(v => v.IsNotNullOrEmpty()).WithMessage("Case Id cannot be empty.");
        }
    }
}
