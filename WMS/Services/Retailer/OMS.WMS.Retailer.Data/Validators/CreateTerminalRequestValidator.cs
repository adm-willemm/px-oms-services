using BuildingBlocks.Domain;
using FluentValidation;

namespace OMS.WMS.Retailer.Data.Validators;

public class CreateTerminalRequestValidator : AbstractValidator<RetailerTerminalDto>
{
    public CreateTerminalRequestValidator()
    {
        RuleFor(x => x.CommisionClass).NotEmpty();
        RuleFor(x => x.TemplateName).NotEmpty();
        RuleFor(x => x.FinancialClass).NotEmpty();
        RuleFor(x => x.TerminalNumber).NotEmpty();
        RuleFor(x => x.TerminalTypeId).NotEmpty();
    }
}