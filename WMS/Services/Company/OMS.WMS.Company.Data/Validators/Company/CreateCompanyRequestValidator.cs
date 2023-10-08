using FluentValidation;
using OMS.WMS.Company.Data.Requests.Companies;

namespace OMS.WMS.Company.Data.Validators.Company;

public class CreateCompanyRequestValidator : AbstractValidator<CreateCompanyRequest>
{
    public CreateCompanyRequestValidator()
    {
        RuleFor(x => x.CKRegNo).NotEmpty();
        RuleFor(x => x.BBBEEAffidavit).NotEmpty();
        RuleFor(x => x.Code).NotEmpty();
        RuleFor(x => x.SequenceNumber).NotEmpty();
        RuleFor(x => x.TaxName).NotEmpty();
        RuleFor(x => x.BusinessCategory).NotEmpty();
        RuleFor(x => x.TradingAs).NotEmpty();
        RuleFor(x => x.VatRegNumber).NotEmpty().When(x => x.IsVatRegistered);
        RuleFor(x => x.RegionId).NotNull().NotEqual(Guid.Empty);
    }
}