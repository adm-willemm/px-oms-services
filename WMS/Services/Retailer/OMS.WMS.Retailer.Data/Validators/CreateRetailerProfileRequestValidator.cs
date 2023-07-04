using FluentValidation;
using OMS.WMS.Retailer.Data.Requests;

namespace OMS.WMS.Retailer.Data.Validators;

public class CreateRetailerProfileRequestValidator : AbstractValidator<CreateRetailerProfileRequest>
{
    public CreateRetailerProfileRequestValidator()
    {
        RuleFor(x => x.RetailerName).NotEmpty();
        RuleFor(x => x.CompanyId).NotNull().NotEqual(Guid.Empty);
        RuleFor(x => x.TradingName).NotEmpty();
        RuleFor(x => x.Country).NotEmpty();
        RuleFor(x => x.Region).NotEmpty();
        RuleFor(x => x.BusinessType).NotEmpty();
        RuleFor(x => x.Category).NotEmpty();
        RuleFor(x => x.TradingName).NotEmpty();
        RuleFor(x => x.ChannelIdentificationNumber).NotEmpty();
        RuleFor(x => x.CompanyRegistrationNumber).NotEmpty();
        RuleFor(x => x.SalesCommission).NotEmpty();
        RuleFor(x => x.ValidationsCommission).NotEmpty();
        RuleFor(x => x.Description).NotEmpty();
        RuleFor(x => x.Segment).NotEmpty();
        RuleFor(x => x.VatNumber).NotEmpty().When(x => x.IsVatRegistered);
        RuleForEach(x => x.TerminalRequests).NotNull().SetValidator(new CreateTerminalRequestValidator());
    }
}