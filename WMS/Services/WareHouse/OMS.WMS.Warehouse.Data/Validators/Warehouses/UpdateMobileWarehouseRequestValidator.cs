using FluentValidation;
using OMS.WMS.Warehouse.Data.Models.Requests.MobileWarehouse;

namespace OMS.WMS.Warehouse.Data.Validators.Warehouses;

public class UpdateMobileWarehouseRequestValidator : AbstractValidator<UpdateMobileWarehouseRequest>
{
    public UpdateMobileWarehouseRequestValidator()
    {
        RuleFor(x => x.VehicelTypeId).GreaterThanOrEqualTo(1);
        RuleFor(x => x.MakeModel).NotEmpty();
        RuleFor(x => x.RegistrationNo).NotEmpty();
    }
}