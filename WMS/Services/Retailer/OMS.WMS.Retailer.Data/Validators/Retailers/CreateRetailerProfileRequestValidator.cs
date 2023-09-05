using FluentValidation;
using OMS.WMS.Retailer.Data.Requests.Retailer;

namespace OMS.WMS.Retailer.Data.Validators.Retailers;

public class CreateRetailerProfileRequestValidator : AbstractValidator<CreateRetailerProfileRequest>
{
    public CreateRetailerProfileRequestValidator()
    {
        RuleFor(x => x.RetailerTypeId).GreaterThan(0);
        RuleFor(x => x.RetailerId).NotEmpty();
        RuleFor(x => x.OnlineType).NotEmpty();
        RuleFor(x => x.OnlinePriv).NotEmpty();
        RuleFor(x => x.ITCRiskType).NotEmpty();
        RuleFor(x => x.DepositAmount).NotEmpty();
        RuleFor(x => x.DDRID).NotEmpty();
        RuleFor(x => x.RouteNumber).NotEmpty();
        RuleFor(x => x.CommissionClass).NotEmpty();
        RuleFor(x => x.CashingType).NotEmpty();
        RuleFor(x => x.StoreTypeId).GreaterThan(0);
        RuleFor(x => x.StoreType).NotEmpty();
        RuleFor(x => x.B2BChannelId).NotEmpty();
        RuleFor(x => x.PaymentTypeId).GreaterThan(0);
        RuleFor(x => x.MagisterialDistrict).NotEmpty();
        RuleFor(x => x.SalesClass).NotEmpty();
        RuleFor(x => x.APPC).NotEmpty();   
    }
}