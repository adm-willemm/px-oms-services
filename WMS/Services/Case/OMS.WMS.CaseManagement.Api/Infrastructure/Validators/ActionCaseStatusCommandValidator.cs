using FluentValidation;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Validators
{
    public class ActionCaseStatusCommandValidator : AbstractValidator<ActionCaseStatusCommand>
    {
        public ActionCaseStatusCommandValidator()
        {
            RuleFor(model => model).NotNull();
            RuleFor(model => model.ActionCaseStatusInputModel.CRMCaseId).NotEqual(Guid.Empty);
            RuleFor(model => model.ActionCaseStatusInputModel.ContextUserId).NotEqual(Guid.Empty);
            RuleFor(model => model.ActionCaseStatusInputModel.NewStatus).NotNull();
        }
    }
}
