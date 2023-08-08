using BuildingBlocks.Domain.Models;
using FluentValidation;

namespace OMS.WMS.Retailer.Data.Validators.Retailers;

public class CreateRetailerProfileRequestValidator : AbstractValidator<RetailerProfileDto>
{
    public CreateRetailerProfileRequestValidator()
    {
        RuleFor(x => x.RetailerId).NotEmpty();
        RuleFor(x => x.CompanyId).NotNull().NotEqual(Guid.Empty);
        RuleFor(x => x.OnlineType).NotEmpty();
        RuleFor(x => x.OnlinePriv).NotEmpty();
        RuleFor(x => x.ITCRiskType).NotEmpty();
        RuleFor(x => x.DepositAmount).NotEmpty();
        RuleFor(x => x.DDRID).NotEmpty();
        RuleFor(x => x.RouteNumber).NotEmpty();
        RuleFor(x => x.CommissionClass).NotEmpty();
        RuleFor(x => x.CashingType).NotEmpty();
        RuleFor(x => x.StoreType).NotEmpty();
        RuleFor(x => x.B2BChannelId).NotEmpty();
        RuleFor(x => x.ApprovedBy).NotEmpty();
        RuleFor(x => x.MagisterialDistrict).NotEmpty();
        RuleFor(x => x.SalesClass).NotEmpty();
        RuleFor(x => x.APPC).NotEmpty();
        RuleFor(x => x.SalesClass).NotEmpty();
        RuleForEach(x => x.RetailerTerminals).NotNull().SetValidator(new CreateTerminalRequestValidator());
    }
}