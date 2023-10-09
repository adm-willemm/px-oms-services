using FluentValidation;
using OMS.WMS.Company.Data.Requests.Retailer;

namespace OMS.WMS.Company.Data.Validators.Retailers;

public class CreateTerminalRequestValidator : AbstractValidator<CreateTerminalRequest>
{
    public CreateTerminalRequestValidator()
    {
        RuleFor(x => x.TerminalTypeId).GreaterThan(0);
        RuleFor(x => x.CommisionClass).NotEmpty();
        RuleFor(x => x.TemplateName).NotEmpty();
        RuleFor(x => x.FinancialClass).NotEmpty();
        RuleFor(x => x.TerminalNumber).NotEmpty();
    }
}