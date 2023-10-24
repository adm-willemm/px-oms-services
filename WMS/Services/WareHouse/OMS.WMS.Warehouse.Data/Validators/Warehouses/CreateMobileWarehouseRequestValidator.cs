using FluentValidation;
using OMS.WMS.Warehouse.Data.Models.Requests.MobileWarehouse;

namespace OMS.WMS.Warehouse.Data.Validators.Warehouses;

public class CreateMobileWarehouseRequestValidator : AbstractValidator<CreateMobileWarehouseRequest>
{
    public CreateMobileWarehouseRequestValidator()
    {
        RuleFor(x => x.VehicleTypeId).GreaterThanOrEqualTo(1);
        RuleFor(x => x.MakeModel).NotEmpty();
        RuleFor(x => x.RegistrationNo).NotEmpty();
    }
}