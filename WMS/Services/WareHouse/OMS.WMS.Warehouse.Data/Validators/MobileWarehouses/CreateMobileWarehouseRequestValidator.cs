using BuildingBlocks.Domain.Models;
using FluentValidation;

namespace OMS.WMS.Warehouse.Data.Validators.MobileWarehouses;

public class CreateMobileWarehouseRequestValidator : AbstractValidator<MobileWarehouseDto>
{
    public CreateMobileWarehouseRequestValidator()
    {
        RuleFor(x => x.VehicelTypeId).GreaterThanOrEqualTo(1);
        RuleFor(x => x.MakeModel).NotEmpty();
        RuleFor(x => x.RegistrationNo).NotEmpty();
    }
}