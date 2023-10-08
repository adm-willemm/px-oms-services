using FluentValidation;
using OMS.WMS.Company.Data.Requests.Retailer;

namespace OMS.WMS.Company.Data.Validators.Retailers;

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