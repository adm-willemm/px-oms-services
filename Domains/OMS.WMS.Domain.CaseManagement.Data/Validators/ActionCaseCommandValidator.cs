using FluentValidation;
using OMS.WMS.Domain.CaseManagement.Data.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Domain.CaseManagement.Data.Validators
{
    public class ActionCaseCommandValidator : AbstractValidator<ActionCaseCommand>
    {
        public ActionCaseCommandValidator()
        {
            RuleFor(model => model).NotNull();
            RuleFor(model => model.CRMCaseId).NotEqual(Guid.Empty);
            RuleFor(model => model.ContextUserId).NotEqual(Guid.Empty);
            RuleFor(model => model.NewStatus).NotNull();
        }
    }
}
