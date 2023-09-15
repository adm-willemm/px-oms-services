using FluentValidation;
using OMS.WMS.Retailer.Data.Requests.Retailers;

namespace OMS.WMS.Retailer.Data.Validators.Retailers;

public class UpdateTerminalRequestValidator : AbstractValidator<UpdateTerminalRequest>
{
    public UpdateTerminalRequestValidator()
    {
        RuleFor(x => x.TerminalTypeId).GreaterThan(0);
        RuleFor(x => x.CommisionClass).NotEmpty();
        RuleFor(x => x.TemplateName).NotEmpty();
        RuleFor(x => x.FinancialClass).NotEmpty();
        RuleFor(x => x.TerminalNumber).NotEmpty();
    }
}