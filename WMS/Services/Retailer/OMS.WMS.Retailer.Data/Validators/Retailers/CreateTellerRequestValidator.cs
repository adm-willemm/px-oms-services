using FluentValidation;
using OMS.WMS.Retailer.Data.Requests.Retailer;

namespace OMS.WMS.Retailer.Data.Validators.Retailers;

public class CreateTellerRequestValidator : AbstractValidator<List<CreateTellerRequest>>
{
    public CreateTellerRequestValidator()
    {
        //RuleFor(x => x.TellerType).NotEmpty();
        //RuleFor(x => x.TemplateName).NotEmpty();
        //RuleFor(x => x.FinancialClass).NotEmpty();
        //RuleFor(x => x.TellerNumber).NotEmpty();
        //RuleFor(x => x.DefaultLangCode).NotEmpty();
    }
}