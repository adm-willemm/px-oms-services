using FluentValidation;

namespace OMS.WMS.Company.Data.Validators.Retailers;

public class CreateRetailerProfileRequestValidator : AbstractValidator<BuildingBlocks.Domain.Models.RetailerProfileDto>
{
    public CreateRetailerProfileRequestValidator()
    {
        //RuleFor(x => x.RetailerTypeId).GreaterThan(0);
        RuleFor(x => x.RetailerId).NotEmpty();
        //RuleFor(x => x.OnlineType).NotEmpty();
        //RuleFor(x => x.OnlinePriv).NotEmpty();
        //RuleFor(x => x.ITCRiskType).NotEmpty();
        //RuleFor(x => x.ITCRiskScore).GreaterThan(0);
        //RuleFor(x => x.DepositAmount).NotEmpty();
        //RuleFor(x => x.CommissionClassId).NotEmpty();
        //RuleFor(x => x.CashingType).NotEmpty();
        //RuleFor(x => x.StoreTypeId).GreaterThan(0);
        //RuleFor(x => x.StoreType).NotEmpty();
        //RuleFor(x => x.PaymentTypeId).GreaterThan(0);
        //RuleFor(x => x.MagisterialDistrict).NotEmpty();
        //RuleFor(x => x.Code).NotEmpty();
        RuleFor(x => x.CompanyId).NotEmpty();        
    }
}