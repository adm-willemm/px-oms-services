using BuildingBlocks.Domain.Models;
using FluentValidation;

namespace OMS.WMS.Company.Data.Validators.Retailers;

public class CreateTerminalRequestValidator : AbstractValidator<RetailerTerminalDto>
{
    public CreateTerminalRequestValidator()
    {
        RuleFor(x => x.TerminalTypeId).GreaterThan(0);
        RuleFor(x => x.CommissionClassId).GreaterThan(0);
        //RuleFor(x => x.TemplateName).NotEmpty();
        RuleFor(x => x.FinancialClassId).GreaterThan(0);
        //RuleFor(x => x.TerminalNumber).NotEmpty().Must(x => int.TryParse(x, out var val) && val > 0)
        //                .WithMessage("Invalid Terminal Number.");
       
    }
}