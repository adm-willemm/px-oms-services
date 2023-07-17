using FluentValidation;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands.CrmCase;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Validators
{
    public class UpdateCaseCommandValidator : AbstractValidator<UpdateCaseCommand>
    {
        public UpdateCaseCommandValidator()
        {
            RuleFor(model => model).NotNull();
            RuleFor(model => model.UpdateCaseInputModel.CRMCase)
                .ChildRules(child =>
                {
                    child.RuleFor(c => c.Company).NotNull();
                    child.RuleFor(c => c.Company.RetailerProfile).NotNull();
                    child.RuleFor(c => c.CurrentStatusId).NotEqual(0);
                });
        }
    }
}
