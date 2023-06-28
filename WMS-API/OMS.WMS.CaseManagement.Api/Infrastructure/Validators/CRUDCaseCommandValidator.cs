using FluentValidation;
using OMS.WMS.CaseManagement.Api.Infrastructure.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.CaseManagement.Api.Infrastructure.Validators
{
    public class CRUDCaseCommandValidator : AbstractValidator<CRUDCaseCommand>
    {
        public CRUDCaseCommandValidator()
        {
            RuleFor(model => model).NotNull();
            RuleFor(model => model.CRMCase)
                .ChildRules(child =>
                {
                    child.RuleFor(c => c.Company).NotNull();
                    child.RuleFor(c => c.Company.RetailerProfile).NotNull();
                    child.RuleFor(c => c.CurrentStatusId).NotEqual(0);
                });
        }
    }
}
